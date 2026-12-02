using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Beam.DamXien;

namespace HtStructural.Addin.Features.Rebar.Beam;

using Parameter = Autodesk.Revit.DB.Parameter;

[Transaction(TransactionMode.Manual)]
[Regeneration(RegenerationOption.Manual)]
public class SlopedBeamDetailingCommand : IExternalCommand
{
	private class opsCNLZFjbDxAihy75ql : ISelectionFilter
	{
		private static object aawBlOXEsw62y339HaMJ;

		public bool AllowElement(Element element_0)
		{
			Category category = element_0.Category;
			if (category != null && category.Id.Value == -2001320L)
			{
				return UdLU3OvE5HN(element_0);
			}
			return false;
		}

		public bool AllowReference(Reference reference_0, XYZ xyz_0)
		{
			return false;
		}

		internal static bool rLDjgSXEH7qKLCMGtf13()
		{
			return aawBlOXEsw62y339HaMJ == null;
		}
	}

	internal static object TsGsinwZ405kFgHoX1EN;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIDocument activeUIDocument = externalCommandData_0.Application.ActiveUIDocument;
		Document document = activeUIDocument.Document;
		try
		{
			List<Element> list = evBU37xMI7r(activeUIDocument);
			if (list == null || list.Count == 0)
			{
				return Result.Cancelled;
			}
			SlopedBeamDetailingContext slopedBeamDetailingContext2 = JX8U3au3qbn(document, list);
			SlopedBeamDetailingViewModel slopedBeamDetailingViewModel = new SlopedBeamDetailingViewModel(activeUIDocument, document, slopedBeamDetailingContext2);
			SlopedBeamDetailingWindow slopedBeamDetailingWindow2 = new SlopedBeamDetailingWindow();
			slopedBeamDetailingWindow2.DataContext = slopedBeamDetailingViewModel;
			slopedBeamDetailingWindow2.ShowDialog();
			if (slopedBeamDetailingViewModel.ShouldCreateRebar)
			{
				using Transaction transaction = new Transaction(document, "Tạo thép dầm xiên");
				transaction.Start();
				try
				{
					new SlopedBeamRebarCreator(document).EXTemvdLmMs(slopedBeamDetailingContext2);
					transaction.Commit();
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					TaskDialog.Show(Strings.Common_Dialog_Error, "Có lỗi khi tạo thép: " + ex.Message);
					return Result.Failed;
				}
			}
			return Result.Succeeded;
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return Result.Cancelled;
		}
		catch (Exception ex3)
		{
			string_0 = ex3.Message;
			return Result.Failed;
		}
	}

	private List<Element> evBU37xMI7r(UIDocument uidocument_0)
	{
		opsCNLZFjbDxAihy75ql selectionFilter = new opsCNLZFjbDxAihy75ql();
		try
		{
			return (from r in uidocument_0.Selection.PickObjects(ObjectType.Element, selectionFilter, "Chọn các dầm xiên (bấm Finish để hoàn thành)")
				select uidocument_0.Document.GetElement(r)).ToList();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			return null;
		}
	}

	private static bool UdLU3OvE5HN(Element element_0)
	{
		if (!(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve is Line))
		{
			return false;
		}
		return true;
	}

	private double so8U3qGfAGR(Element element_0)
	{
		if (element_0.Location is LocationCurve { Curve: Line curve })
		{
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			double value = endPoint2.Z - endPoint.Z;
			double num = Math.Sqrt(Math.Pow(endPoint2.X - endPoint.X, 2.0) + Math.Pow(endPoint2.Y - endPoint.Y, 2.0));
			if (!(num <= 0.001))
			{
				return Math.Atan2(Math.Abs(value), num);
			}
		}
		return 0.0;
	}

	private double TEWU3gMRNcn(Element element_0)
	{
		if (!(element_0.Location is LocationCurve locationCurve))
		{
			return 0.0;
		}
		return locationCurve.Curve.Length * 304.8;
	}

	private SlopedBeamDetailingContext JX8U3au3qbn(Document document_0, List<Element> list_0)
	{
		SlopedBeamDetailingContext slopedBeamDetailingContext2 = new SlopedBeamDetailingContext
		{
			Doc = document_0
		};
		List<List<Element>> list = AqQU3KOJDor(list_0);
		for (int i = 0; i < list.Count; i++)
		{
			List<Element> list_1 = list[i];
			SlopedBeamGroup slopedBeamGroup = WYhU3kkaRor(list_1);
			slopedBeamGroup.Index = i;
			slopedBeamDetailingContext2.Groups.Add(slopedBeamGroup);
		}
		return slopedBeamDetailingContext2;
	}

	private List<List<Element>> AqQU3KOJDor(List<Element> list_0)
	{
		List<List<Element>> list = new List<List<Element>>();
		List<Element> list2 = list_0.ToList();
		while (list2.Count > 0)
		{
			Element item = list2[0];
			list2.RemoveAt(0);
			List<Element> list3 = new List<Element> { item };
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int num = list2.Count - 1; num >= 0; num--)
				{
					Element element = list2[num];
					bool flag2 = false;
					foreach (Element item2 in list3)
					{
						var (xYZ, xYZ2) = uYwU3ERVRjH(item2);
						var (xYZ3, xYZ4) = uYwU3ERVRjH(element);
						if (xYZ == null || xYZ3 == null)
						{
							continue;
						}
						XYZ xYZ5 = null;
						if (xYZ2.DistanceTo(xYZ3) >= 25.0 / 762.0)
						{
							if (xYZ2.DistanceTo(xYZ4) >= 25.0 / 762.0)
							{
								if (xYZ.DistanceTo(xYZ3) >= 25.0 / 762.0)
								{
									if (xYZ.DistanceTo(xYZ4) < 25.0 / 762.0)
									{
										xYZ5 = xYZ;
									}
								}
								else
								{
									xYZ5 = xYZ;
								}
							}
							else
							{
								xYZ5 = xYZ2;
							}
						}
						else
						{
							xYZ5 = xYZ2;
						}
						if (xYZ5 != null)
						{
							XYZ xYZ6 = (xYZ2 - xYZ).Normalize();
							XYZ source = (xYZ4 - xYZ3).Normalize();
							if (Math.Abs(xYZ6.DotProduct(source)) > 0.999)
							{
								flag2 = true;
								break;
							}
						}
					}
					if (flag2)
					{
						list3.Add(element);
						list2.RemoveAt(num);
						flag = true;
					}
				}
			}
			list.Add(list3);
		}
		return list;
	}

	private (XYZ, XYZ) uYwU3ERVRjH(Element element_0)
	{
		if (!(element_0.Location is LocationCurve { Curve: Line curve }))
		{
			return (null, null);
		}
		return (curve.GetEndPoint(0), curve.GetEndPoint(1));
	}

	private bool BP2U34xH7MJ(Element element_0, Element element_1, XYZ xyz_0)
	{
		var (xYZ, xYZ2) = uYwU3ERVRjH(element_0);
		var (xYZ3, xYZ4) = uYwU3ERVRjH(element_1);
		if (xYZ == null || xYZ2 == null || xYZ3 == null || xYZ4 == null)
		{
			return false;
		}
		XYZ xYZ5 = (xYZ2 - xYZ).Normalize();
		XYZ source = (xYZ4 - xYZ3).Normalize();
		return Math.Abs(xYZ5.DotProduct(source)) > 0.999;
	}

	private bool B3kU3oE3MmD(Element element_0, Element element_1)
	{
		double beamWidth = GetBeamWidth(element_0);
		double beamHeight = GetBeamHeight(element_0);
		double beamWidth2 = GetBeamWidth(element_1);
		double beamHeight2 = GetBeamHeight(element_1);
		if (Math.Abs(beamWidth - beamWidth2) >= 5.0)
		{
			return false;
		}
		return Math.Abs(beamHeight - beamHeight2) < 5.0;
	}

	private SlopedBeamGroup WYhU3kkaRor(List<Element> list_0)
	{
		Element beam = list_0.First();
		double beamWidth = GetBeamWidth(beam);
		double beamHeight = GetBeamHeight(beam);
		List<Element> list = kyLU3AnhD29(list_0);
		double slopeAngle = list.Average((Element element_0) => so8U3qGfAGR(element_0)) * 180.0 / Math.PI;
		string name = string.Join(", ", list.Select((Element element_0) => y56UZsc0wCJ(element_0)).Distinct());
		SlopedBeamGroup slopedBeamGroup = new SlopedBeamGroup
		{
			Name = name,
			Width = beamWidth,
			Height = beamHeight,
			SlopeAngle = slopeAngle
		};
		ttuU3Y0v7eS(slopedBeamGroup, list);
		double num = 0.0;
		foreach (Element item4 in list)
		{
			double num2 = TEWU3gMRNcn(item4);
			double num3 = num + num2;
			List<double> list2 = new List<double> { num, num3 };
			foreach (SlopedBeamSupport support in slopedBeamGroup.Supports)
			{
				if (support.CenterParam > num + 100.0 && support.CenterParam < num3 - 100.0)
				{
					list2.Add(support.CenterParam);
				}
			}
			list2.Sort();
			(XYZ, XYZ) tuple = uYwU3ERVRjH(item4);
			XYZ item = tuple.Item1;
			XYZ item2 = tuple.Item2;
			XYZ xYZ = item;
			XYZ xYZ2 = item2;
			double num4 = Math.Abs(item.X - item2.X);
			double num5 = Math.Abs(item.Y - item2.Y);
			if (num4 <= num5)
			{
				if (!(item.Y <= item2.Y))
				{
					xYZ = item2;
					xYZ2 = item;
				}
			}
			else if (item.X > item2.X)
			{
				xYZ = item2;
				xYZ2 = item;
			}
			double num6 = xYZ?.Z ?? 0.0;
			double num7 = xYZ2?.Z ?? 0.0;
			for (int num8 = 0; num8 < list2.Count - 1; num8++)
			{
				double num9 = list2[num8];
				double num10 = list2[num8 + 1];
				double num11 = num10 - num9;
				double num12 = (num9 - num) / num2;
				double num13 = (num10 - num) / num2;
				double startElevation = num6 + (num7 - num6) * num12;
				double endElevation = num6 + (num7 - num6) * num13;
				SlopedBeamSpan item3 = new SlopedBeamSpan
				{
					Beam = item4,
					Width = GetBeamWidth(item4),
					Height = GetBeamHeight(item4),
					Mark = y56UZsc0wCJ(item4) + ((list2.Count <= 2) ? "" : $".{num8 + 1}"),
					SlopeAngle = so8U3qGfAGR(item4),
					ActualLength = num11,
					Length = num11,
					StartElevation = startElevation,
					EndElevation = endElevation,
					StartParam = num9 - num,
					EndParam = num10 - num
				};
				slopedBeamGroup.Spans.Add(item3);
			}
			num += num2;
		}
		return slopedBeamGroup;
	}

	private List<Element> kyLU3AnhD29(List<Element> list_0)
	{
		object obj;
		if (list_0 == null || list_0.Count <= 1)
		{
			if (list_0 != null)
			{
				obj = list_0.ToList();
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = new List<Element>();
			goto IL_001b;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (Element item in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				num = Math.Min(num, boundingBoxXYZ.Min.X);
				num2 = Math.Max(num2, boundingBoxXYZ.Max.X);
				num3 = Math.Min(num3, boundingBoxXYZ.Min.Y);
				num4 = Math.Max(num4, boundingBoxXYZ.Max.Y);
			}
		}
		double la5ZFc6oQKE = num2 - num;
		double C1DZFTFTxYn = num4 - num3;
		return list_0.OrderBy((Element b) =>
		{
			BoundingBoxXYZ boundingBoxXYZ2 = b.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null)
			{
				return 0.0;
			}
			return (la5ZFc6oQKE <= C1DZFTFTxYn) ? boundingBoxXYZ2.Min.Y : boundingBoxXYZ2.Min.X;
		}).ToList();
		IL_001b:
		return (List<Element>)obj;
	}

	private SlopedBeamSpan YGgU3FG41cM(Element element_0)
	{
		double slopeAngle = so8U3qGfAGR(element_0);
		double num = TEWU3gMRNcn(element_0);
		XYZ xYZ = null;
		XYZ xYZ2 = null;
		if (element_0.Location is LocationCurve { Curve: Line curve })
		{
			xYZ = curve.GetEndPoint(0);
			xYZ2 = curve.GetEndPoint(1);
		}
		return new SlopedBeamSpan
		{
			Beam = element_0,
			Width = GetBeamWidth(element_0),
			Height = GetBeamHeight(element_0),
			Mark = y56UZsc0wCJ(element_0),
			SlopeAngle = slopeAngle,
			ActualLength = num,
			Length = num,
			StartElevation = (xYZ?.Z ?? 0.0),
			EndElevation = (xYZ2?.Z ?? 0.0)
		};
	}

	private void ttuU3Y0v7eS(SlopedBeamGroup slopedBeamGroup_0, List<Element> list_0)
	{
		string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "debug_scan_supports.txt");
		try
		{
			if (!Directory.Exists(Path.GetDirectoryName(path)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
			}
			File.AppendAllText(path, $"\n\n--- Scanning Beams: {DateTime.Now} ---\n");
		}
		catch
		{
		}
		if (list_0.Count == 0)
		{
			return;
		}
		Document document = list_0[0].Document;
		BoundingBoxXYZ boundingBoxXYZ = null;
		foreach (Element item2 in list_0)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 != null)
			{
				if (boundingBoxXYZ != null)
				{
					boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), Math.Min(boundingBoxXYZ.Min.Z, boundingBoxXYZ2.Min.Z));
					boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), Math.Max(boundingBoxXYZ.Max.Z, boundingBoxXYZ2.Max.Z));
				}
				else
				{
					boundingBoxXYZ = new BoundingBoxXYZ
					{
						Min = boundingBoxXYZ2.Min,
						Max = boundingBoxXYZ2.Max
					};
				}
			}
		}
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double num = 1.0;
		double num2 = 2.0;
		Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, boundingBoxXYZ.Min.Z - num2), new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, boundingBoxXYZ.Max.Z + num2));
		List<ElementId> TZ2ZFZeJBj6 = list_0.Select((Element b) => b.Id).ToList();
		List<FamilyInstance> list = (from FamilyInstance x in new FilteredElementCollector(document).WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(new ElementMulticategoryFilter(new List<BuiltInCategory>
			{
				BuiltInCategory.OST_StructuralColumns,
				BuiltInCategory.OST_Columns,
				BuiltInCategory.OST_StructuralFraming
			})).OfClass(typeof(FamilyInstance))
			where !TZ2ZFZeJBj6.Contains(x.Id)
			select x).ToList();
		List<Tuple<SlopedBeamSupport, double>> list2 = new List<Tuple<SlopedBeamSupport, double>>();
		double num3 = 0.0;
		foreach (Element item3 in list_0)
		{
			double num4 = TEWU3gMRNcn(item3);
			Curve curve = (item3.Location as LocationCurve)?.Curve;
			if (curve == null)
			{
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			double num5 = Math.Abs(endPoint2.X - endPoint.X);
			double num6 = Math.Abs(endPoint2.Y - endPoint.Y);
			XYZ xYZ;
			XYZ xYZ2;
			if (num5 <= num6)
			{
				xYZ = ((endPoint.Y >= endPoint2.Y) ? endPoint2 : endPoint);
				xYZ2 = ((endPoint.Y >= endPoint2.Y) ? endPoint : endPoint2);
			}
			else
			{
				xYZ = ((endPoint.X >= endPoint2.X) ? endPoint2 : endPoint);
				xYZ2 = ((endPoint.X >= endPoint2.X) ? endPoint : endPoint2);
			}
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			foreach (FamilyInstance item4 in list)
			{
				XYZ xYZ4 = IuDU3dKwVAD(item4);
				string value = $"Candidate: ID={item4.Id}, Cat={item4.Category.Name}, Mark={WF0U3zCwItO(item4)}, Z={xYZ4.Z:F3}";
				bool flag = NgCU3tiHrqt(item4, item3);
				try
				{
					File.AppendAllText(path, $"Checking {value}. Intersects with beam: {flag}\n");
				}
				catch
				{
				}
				if (!flag)
				{
					continue;
				}
				if (item4.Category.Id.Value == -2001320L)
				{
					if (item4.Location is LocationCurve { Curve: Line curve2 })
					{
						XYZ source = (curve2.GetEndPoint(1) - curve2.GetEndPoint(0)).Normalize();
						double num7 = Math.Abs(xYZ3.DotProduct(source));
						if (num7 > 0.8)
						{
							try
							{
								File.AppendAllText(path, $"  -> SKIPPED (Parallel Beam: Dot={num7:F3})\n");
							}
							catch
							{
							}
							continue;
						}
					}
					XYZ xYZ5 = xYZ2 - xYZ;
					double length = xYZ5.GetLength();
					if (length > 0.001)
					{
						double num8 = (xYZ4 - xYZ).DotProduct(xYZ5.Normalize());
						double num9 = xYZ.Z + (xYZ2.Z - xYZ.Z) * (num8 / length);
						if (item4.Category.Id.Value == -2001330L || item4.Category.Id.Value == -2000100L)
						{
							try
							{
								File.AppendAllText(path, "  -> ACCEPTED (Column): Skipping Z-Check\n");
							}
							catch
							{
							}
						}
						else
						{
							double num10 = GetBeamHeight(item3) / 304.8;
							double num11 = riHUZnb11Wd(item4) / 304.8;
							double num12 = num9 - num10 / 2.0;
							double num13 = xYZ4.Z + num11 / 2.0;
							double num14 = num12 - num13;
							string text = $"BeamZ={num9:F3}, BeamBot={num12:F3}, CandZ={xYZ4.Z:F3}, CandTop={num13:F3}, Gap={num14:F3}";
							if (!(num14 <= 0.5) || num14 < -2.0)
							{
								try
								{
									File.AppendAllText(path, "  -> SKIPPED (Vertical Gap): " + text + "\n");
								}
								catch
								{
								}
								continue;
							}
						}
					}
				}
				XYZ xYZ6 = (((item4.Category.Id.Value == -2001330L || item4.Category.Id.Value == -2000100L) && item4.Location is LocationPoint locationPoint) ? new XYZ(locationPoint.Point.X, locationPoint.Point.Y, xYZ.Z) : xYZ4);
				XYZ xYZ7 = xYZ6 - xYZ;
				double num15 = xYZ3.X * xYZ3.X + xYZ3.Y * xYZ3.Y;
				double num16 = 0.0;
				if (num15 <= 0.0001)
				{
					if (!(Math.Abs(xYZ3.Z) <= 0.99))
					{
						num16 = xYZ7.Z * xYZ3.Z;
					}
				}
				else
				{
					num16 = (xYZ7.X * xYZ3.X + xYZ7.Y * xYZ3.Y) / num15;
				}
				double num17 = num16 * 304.8;
				try
				{
					File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "debug_support_scan.txt"), $"\nSUPPORT: {WF0U3zCwItO(item4)} (ID={item4.Id})\n  Beam startNode=({xYZ.X:F2},{xYZ.Y:F2},{xYZ.Z:F2}), vec=({xYZ3.X:F3},{xYZ3.Y:F3},{xYZ3.Z:F3})\n  Beam HorizontalFactor={num15:F4}\n  Support Point=({xYZ6.X:F2},{xYZ6.Y:F2},{xYZ6.Z:F2})\n  localParamFeet={num16:F3} (dist_XY/cos(a)), localParamMM={num17:F0}\n");
				}
				catch
				{
				}
				if (!(num17 < -300.0) && !(num17 > num4 + 300.0))
				{
					double num18 = num3 + num17;
					SlopedBeamSupport item = new SlopedBeamSupport
					{
						Element = item4,
						HostBeamId = item3.Id,
						Name = WF0U3zCwItO(item4),
						Width = lfkUZVtTtur(item4, xYZ3),
						Height = riHUZnb11Wd(item4),
						CenterParam = num18,
						IsColumn = (item4.Category.Id.Value == -2001330L || item4.Category.Id.Value == -2000100L),
						IsBeam = (item4.Category.Id.Value == -2001320L),
						Elevation = xYZ4.Z
					};
					list2.Add(new Tuple<SlopedBeamSupport, double>(item, num18));
				}
			}
			num3 += num4;
		}
		gCnU3plToZo(slopedBeamGroup_0, list2);
	}

	private XYZ IuDU3dKwVAD(Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			if (element_0.Location is LocationPoint locationPoint)
			{
				return locationPoint.Point;
			}
			if (element_0.Location is LocationCurve locationCurve)
			{
				return (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0;
			}
			return XYZ.Zero;
		}
		return (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
	}

	private void gCnU3plToZo(SlopedBeamGroup slopedBeamGroup_0, List<Tuple<SlopedBeamSupport, double>> list_0)
	{
		double num = 500.0;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		List<Tuple<SlopedBeamSupport, double>> list = list_0.OrderBy((Tuple<SlopedBeamSupport, double> x) => x.Item2).ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (hashSet.Contains(list[num2].Item1.Element.Id))
			{
				continue;
			}
			List<SlopedBeamSupport> list2 = new List<SlopedBeamSupport>();
			list2.Add(list[num2].Item1);
			hashSet.Add(list[num2].Item1.Element.Id);
			for (int num3 = num2 + 1; num3 < list.Count; num3++)
			{
				if (!(Math.Abs(list[num3].Item2 - list[num2].Item2) >= num) && !hashSet.Contains(list[num3].Item1.Element.Id))
				{
					list2.Add(list[num3].Item1);
					hashSet.Add(list[num3].Item1.Element.Id);
				}
			}
			SlopedBeamSupport slopedBeamSupport = (from x in list2
				orderby (!x.IsColumn) ? 1 : 0, x.Width descending
				select x).FirstOrDefault();
			if (slopedBeamSupport != null)
			{
				slopedBeamSupport.Name = $"G{slopedBeamGroup_0.Supports.Count + 1}";
				slopedBeamGroup_0.Supports.Add(slopedBeamSupport);
			}
		}
		if (slopedBeamGroup_0.Supports.Count == 0)
		{
			slopedBeamGroup_0.Supports.Add(new SlopedBeamSupport
			{
				Name = "G1",
				Width = 300.0,
				Height = 300.0,
				CenterParam = 0.0
			});
			slopedBeamGroup_0.Supports.Add(new SlopedBeamSupport
			{
				Name = "G2",
				Width = 300.0,
				Height = 300.0,
				CenterParam = slopedBeamGroup_0.Spans.Sum((SlopedBeamSpan s) => s.ActualLength)
			});
		}
	}

	private bool NgCU3tiHrqt(Element element_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		BoundingBoxXYZ boundingBoxXYZ2 = element_1.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null || boundingBoxXYZ2 == null)
		{
			return false;
		}
		bool num = !(boundingBoxXYZ.Max.X <= boundingBoxXYZ2.Min.X) && boundingBoxXYZ.Min.X < boundingBoxXYZ2.Max.X;
		bool flag = !(boundingBoxXYZ.Max.Y <= boundingBoxXYZ2.Min.Y) && boundingBoxXYZ.Min.Y < boundingBoxXYZ2.Max.Y;
		bool flag2 = !(boundingBoxXYZ.Max.Z <= boundingBoxXYZ2.Min.Z) && boundingBoxXYZ.Min.Z < boundingBoxXYZ2.Max.Z;
		return num & flag & flag2;
	}

	private string WF0U3zCwItO(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0025;
			}
		}
		obj = "Support";
		goto IL_0025;
		IL_0025:
		return (string)obj;
	}

	private double lfkUZVtTtur(Element element_0, XYZ xyz_0 = null)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return 300.0;
		}
		double num = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
		double num2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
		if (xyz_0 != null)
		{
			double x = xyz_0.X;
			double y = xyz_0.Y;
			double num3 = Math.Sqrt(x * x + y * y);
			if (!(num3 <= 0.001))
			{
				x /= num3;
				y /= num3;
				return Math.Abs(num * x) + Math.Abs(num2 * y);
			}
		}
		return Math.Min(num, num2);
	}

	private double riHUZnb11Wd(Element element_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return 300.0;
		}
		return (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
	}

	private double GetBeamWidth(Element beam)
	{
		string[] array = new string[4] { "b", "Width", "bề rộng", "Bề rộng" };
		int num = 0;
		Parameter parameter2;
		while (true)
		{
			if (num < array.Length)
			{
				string name = array[num];
				if (beam is FamilyInstance { Symbol: not null } familyInstance)
				{
					Parameter parameter = familyInstance.Symbol.LookupParameter(name);
					if (parameter != null && parameter.HasValue)
					{
						return parameter.AsDouble() * 304.8;
					}
				}
				ElementId typeId = beam.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId)
				{
					Element element = beam.Document.GetElement(typeId);
					if (element != null)
					{
						parameter2 = element.LookupParameter(name);
						if (parameter2 != null && parameter2.HasValue)
						{
							break;
						}
					}
				}
				num++;
				continue;
			}
			return 300.0;
		}
		return parameter2.AsDouble() * 304.8;
	}

	private double GetBeamHeight(Element beam)
	{
		string[] array = new string[4] { "h", "Height", "chiều cao", "Chiều cao" };
		foreach (string name in array)
		{
			if (beam is FamilyInstance { Symbol: not null } familyInstance)
			{
				Parameter parameter = familyInstance.Symbol.LookupParameter(name);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble() * 304.8;
				}
			}
			ElementId typeId = beam.GetTypeId();
			if (!(typeId != null) || !(typeId != ElementId.InvalidElementId))
			{
				continue;
			}
			Element element = beam.Document.GetElement(typeId);
			if (element != null)
			{
				Parameter parameter2 = element.LookupParameter(name);
				if (parameter2 != null && parameter2.HasValue)
				{
					return parameter2.AsDouble() * 304.8;
				}
			}
		}
		return 500.0;
	}

	private string y56UZsc0wCJ(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_004e;
			}
		}
		obj = $"DX-{element_0.Id.Value}";
		goto IL_004e;
		IL_004e:
		return (string)obj;
	}

	[CompilerGenerated]
	private double YKUUZH2sPP9(Element element_0)
	{
		return so8U3qGfAGR(element_0);
	}

	[CompilerGenerated]
	private string BacUZUA2eRa(Element element_0)
	{
		return y56UZsc0wCJ(element_0);
	}

	internal static bool mfDsqpwZoXCSbdCVf8GR()
	{
		return TsGsinwZ405kFgHoX1EN == null;
	}
}
