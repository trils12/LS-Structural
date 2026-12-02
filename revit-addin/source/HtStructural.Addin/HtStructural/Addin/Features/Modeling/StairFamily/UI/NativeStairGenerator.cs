using System;
using System.Collections.Generic;
using System.Globalization;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class NativeStairGenerator
{
	private readonly Document pgNcd6R6Icx;

	private static object C805fDrLjIQ1XcsLfKva;

	public NativeStairGenerator(Document document_1)
	{
		pgNcd6R6Icx = document_1 ?? throw new ArgumentNullException("document");
	}

	public NativeStairResult Generate(StairLayout layout, NativeStairOptions options, XYZ placementPoint)
	{
		if (layout != null)
		{
			if (options != null)
			{
				if (placementPoint != null)
				{
					if (!pgNcd6R6Icx.IsModifiable)
					{
						if (!string.Equals(pgNcd6R6Icx.Title, options.DocumentTitle, StringComparison.Ordinal))
						{
							throw new InvalidOperationException("Project đang hoạt động đã thay đổi. Hãy đóng và mở lại cửa sổ thiết kế cầu thang.");
						}
						Level level = dQZcdbDV0lS<Level>(options.BaseLevelId, "Base Level");
						Level level2 = dQZcdbDV0lS<Level>(options.TopLevelId, "Top Level");
						if (level2.Elevation > level.Elevation + 1E-09)
						{
							double num = EkXcdQKaqqx(level2.Elevation - level.Elevation);
							if (!(Math.Abs(layout.FloorToFloorMm - num) > 1.0))
							{
								StairsType stairsType = dQZcdbDV0lS<StairsType>(options.StairTypeId, "Stairs Type");
								StairsRunType stairsRunType = dQZcdbDV0lS<StairsRunType>(options.RunTypeId, "Run Type");
								StairsLandingType stairsLandingType = dQZcdbDV0lS<StairsLandingType>(options.LandingTypeId, "Landing Type");
								RC3cdDyDeH0(layout, stairsType);
								NativeStairGeometry nativeStairGeometry = NativeStairGeometryBuilder.Pl4cYNrh12y(layout);
								XYZ xyz_ = new XYZ(placementPoint.X, placementPoint.Y, 0.0);
								StairFailureCollector stairFailureCollector2 = new StairFailureCollector();
								ElementId elementId = ElementId.InvalidElementId;
								bool flag = false;
								using (StairsEditScope stairsEditScope = new StairsEditScope(pgNcd6R6Icx, "HT Structural - Tạo thang kiến trúc"))
								{
									try
									{
										elementId = stairsEditScope.Start(level.Id, level2.Id);
										using (Transaction transaction = new Transaction(pgNcd6R6Icx, "HT Structural - Tạo vế và chiếu nghỉ"))
										{
											transaction.Start();
											FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
											failureHandlingOptions.SetFailuresPreprocessor(stairFailureCollector2);
											transaction.SetFailureHandlingOptions(failureHandlingOptions);
											Stairs stairs = dQZcdbDV0lS<Stairs>(elementId, "Stairs");
											if (stairs.GetTypeId().bqynAg4Pog4() != stairsType.Id.bqynAg4Pog4())
											{
												stairs.ChangeTypeId(stairsType.Id);
											}
											stairs.DesiredRisersNumber = layout.TotalRisers;
											stairs.ActualTreadDepth = YJEcdwjoDkw(layout.TreadMm);
											foreach (NativeStairRun run in nativeStairGeometry.Runs)
											{
												StairsRun stairsRun = H23cd3rcdHW(elementId, layout, run, xyz_);
												if (stairsRun.GetTypeId().bqynAg4Pog4() != stairsRunType.Id.bqynAg4Pog4())
												{
													stairsRun.ChangeTypeId(stairsRunType.Id);
												}
											}
											foreach (NativeStairLanding landing in nativeStairGeometry.Landings)
											{
												CurveLoop curveLoop = kyUcdRl8cXP(layout, landing.Boundary, xyz_);
												StairsLanding stairsLanding = StairsLanding.CreateSketchedLanding(pgNcd6R6Icx, elementId, curveLoop, YJEcdwjoDkw(landing.BaseElevationMm));
												if (stairsLanding.GetTypeId().bqynAg4Pog4() != stairsLandingType.Id.bqynAg4Pog4())
												{
													stairsLanding.ChangeTypeId(stairsLandingType.Id);
												}
											}
											if (transaction.Commit() != TransactionStatus.Committed)
											{
												throw new InvalidOperationException((stairFailureCollector2.Errors.Count <= 0) ? "Revit không commit được transaction tạo hình học thang." : ("Revit không tạo được hình học thang: " + string.Join(" | ", stairFailureCollector2.Errors)));
											}
										}
										stairsEditScope.Commit(stairFailureCollector2);
										flag = stairFailureCollector2.Errors.Count == 0;
									}
									catch
									{
										if (stairsEditScope.IsActive)
										{
											stairsEditScope.Cancel();
										}
										throw;
									}
								}
								if (!flag)
								{
									throw new InvalidOperationException("Revit đã hoàn tác cầu thang: " + string.Join(" | ", stairFailureCollector2.Errors));
								}
								LtvcdJnCDuE(elementId, options);
								NativeStairResult nativeStairResult2 = new NativeStairResult();
								nativeStairResult2.StairId = elementId;
								nativeStairResult2.RunCount = nativeStairGeometry.Runs.Count;
								nativeStairResult2.LandingCount = nativeStairGeometry.Landings.Count;
								nativeStairResult2.Warnings.AddRange(stairFailureCollector2.Warnings);
								return nativeStairResult2;
							}
							throw new InvalidOperationException("Chiều cao thiết kế chưa khớp khoảng cách giữa Base Level và Top Level.");
						}
						throw new InvalidOperationException("Top Level phải cao hơn Base Level.");
					}
					throw new InvalidOperationException("Project đang có transaction mở, chưa thể bắt đầu StairsEditScope.");
				}
				throw new ArgumentNullException("placementPoint");
			}
			throw new ArgumentNullException("options");
		}
		throw new ArgumentNullException("layout");
	}

	private StairsRun H23cd3rcdHW(ElementId elementId_0, StairLayout stairLayout_0, NativeStairRun nativeStairRun_0, XYZ xyz_0)
	{
		if (nativeStairRun_0.Sketch != null)
		{
			return P3gcdZY6k4I(elementId_0, stairLayout_0, nativeStairRun_0, xyz_0);
		}
		if (nativeStairRun_0.RiserCount < 1 || nativeStairRun_0.WidthMm <= 1.0 || nativeStairRun_0.DepthMm <= 1.0)
		{
			throw new InvalidOperationException("Dữ liệu hình học của vế thang không hợp lệ.");
		}
		StairPlanPoint stairPlanPoint = L8ecdhtFLAV(new StairPlanPoint(0.0 - nativeStairRun_0.Direction.Y, nativeStairRun_0.Direction.X), nativeStairRun_0.WidthMm / 2.0);
		StairPlanPoint stairPlanPoint2 = IMncdGPoK38(nativeStairRun_0.Start, stairPlanPoint);
		StairPlanPoint stairPlanPoint3 = Add(nativeStairRun_0.Start, stairPlanPoint);
		StairPlanPoint second = L8ecdhtFLAV(nativeStairRun_0.Direction, nativeStairRun_0.DepthMm);
		StairPlanPoint stairPlanPoint_ = Add(stairPlanPoint2, second);
		StairPlanPoint stairPlanPoint_2 = Add(stairPlanPoint3, second);
		List<Curve> boundaryCurves = new List<Curve>
		{
			Line.CreateBound(Pf8cdBQLU5k(stairLayout_0, stairPlanPoint2, xyz_0), Pf8cdBQLU5k(stairLayout_0, stairPlanPoint_, xyz_0)),
			Line.CreateBound(Pf8cdBQLU5k(stairLayout_0, stairPlanPoint3, xyz_0), Pf8cdBQLU5k(stairLayout_0, stairPlanPoint_2, xyz_0))
		};
		int num = (nativeStairRun_0.EndsWithRiser ? Math.Max(1, nativeStairRun_0.RiserCount - 1) : nativeStairRun_0.RiserCount);
		double num2 = nativeStairRun_0.DepthMm / (double)num;
		List<Curve> list = new List<Curve>();
		for (int i = 0; i < nativeStairRun_0.RiserCount; i++)
		{
			double double_ = Math.Min(nativeStairRun_0.DepthMm, (double)i * num2);
			StairPlanPoint stairPlanPoint4 = Add(nativeStairRun_0.Start, L8ecdhtFLAV(nativeStairRun_0.Direction, double_));
			StairPlanPoint stairPlanPoint_3 = IMncdGPoK38(stairPlanPoint4, stairPlanPoint);
			StairPlanPoint stairPlanPoint_4 = Add(stairPlanPoint4, stairPlanPoint);
			list.Add(Line.CreateBound(Pf8cdBQLU5k(stairLayout_0, stairPlanPoint_3, xyz_0), Pf8cdBQLU5k(stairLayout_0, stairPlanPoint_4, xyz_0)));
		}
		double num3 = (double)(nativeStairRun_0.RiserCount - 1) * num2;
		StairPlanPoint stairPlanPoint_5 = Add(nativeStairRun_0.Start, L8ecdhtFLAV(nativeStairRun_0.Direction, num3));
		if (num3 <= 1E-06)
		{
			throw new InvalidOperationException("Vế thang native phải có ít nhất hai đường riser để tạo Stairs Path.");
		}
		List<Curve> stairsPath = new List<Curve> { Line.CreateBound(Pf8cdBQLU5k(stairLayout_0, nativeStairRun_0.Start, xyz_0), Pf8cdBQLU5k(stairLayout_0, stairPlanPoint_5, xyz_0)) };
		return StairsRun.CreateSketchedRun(pgNcd6R6Icx, elementId_0, YJEcdwjoDkw(nativeStairRun_0.BaseElevationMm), boundaryCurves, list, stairsPath);
	}

	private StairsRun P3gcdZY6k4I(ElementId elementId_0, StairLayout stairLayout_0, NativeStairRun nativeStairRun_0, XYZ xyz_0)
	{
		StairSketchData sketch = nativeStairRun_0.Sketch;
		if (nativeStairRun_0.RiserCount < 2 || sketch.Boundaries.Count < 2 || sketch.Risers.Count != nativeStairRun_0.RiserCount || sketch.Paths.Count < 1)
		{
			throw new InvalidOperationException("Sketch bậc rẻ quạt không đủ biên, cổ bậc hoặc đường dẫn.");
		}
		List<Curve> boundaryCurves = fZacdP13MNA(stairLayout_0, sketch.Boundaries, xyz_0);
		List<Curve> riserCurves = fZacdP13MNA(stairLayout_0, sketch.Risers, xyz_0);
		List<Curve> stairsPath = fZacdP13MNA(stairLayout_0, sketch.Paths, xyz_0);
		return StairsRun.CreateSketchedRun(pgNcd6R6Icx, elementId_0, YJEcdwjoDkw(nativeStairRun_0.BaseElevationMm), boundaryCurves, riserCurves, stairsPath);
	}

	private static List<Curve> fZacdP13MNA(StairLayout stairLayout_0, IEnumerable<StairSketchCurve> ienumerable_0, XYZ xyz_0)
	{
		List<Curve> list = new List<Curve>();
		foreach (StairSketchCurve item in ienumerable_0)
		{
			XYZ xYZ = Pf8cdBQLU5k(stairLayout_0, item.Start, xyz_0);
			XYZ xYZ2 = Pf8cdBQLU5k(stairLayout_0, item.End, xyz_0);
			if (xYZ.DistanceTo(xYZ2) > 1E-09)
			{
				if (!item.IsArc)
				{
					list.Add(Line.CreateBound(xYZ, xYZ2));
					continue;
				}
				if (item.ArcPoint != null)
				{
					XYZ pointOnArc = Pf8cdBQLU5k(stairLayout_0, item.ArcPoint, xyz_0);
					list.Add(Arc.Create(xYZ, xYZ2, pointOnArc));
					continue;
				}
				throw new InvalidOperationException("Cung bo góc thang không có điểm giữa.");
			}
			throw new InvalidOperationException("Sketch thang có đoạn thẳng bằng 0.");
		}
		return list;
	}

	private CurveLoop kyUcdRl8cXP(StairLayout stairLayout_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_0, XYZ xyz_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 3)
		{
			throw new InvalidOperationException("Biên chiếu nghỉ không hợp lệ.");
		}
		CurveLoop curveLoop = new CurveLoop();
		for (int i = 0; i < ireadOnlyList_0.Count; i++)
		{
			XYZ xYZ = Pf8cdBQLU5k(stairLayout_0, ireadOnlyList_0[i], xyz_0);
			XYZ xYZ2 = Pf8cdBQLU5k(stairLayout_0, ireadOnlyList_0[(i + 1) % ireadOnlyList_0.Count], xyz_0);
			if (xYZ.DistanceTo(xYZ2) > 1E-09)
			{
				curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
				continue;
			}
			throw new InvalidOperationException("Biên chiếu nghỉ có cạnh bằng 0.");
		}
		return curveLoop;
	}

	private void LtvcdJnCDuE(ElementId elementId_0, NativeStairOptions nativeStairOptions_0)
	{
		if (nativeStairOptions_0.RailingMode == NativeStairRailingMode.KeepDefault)
		{
			return;
		}
		ICollection<ElementId> associatedRailings = dQZcdbDV0lS<Stairs>(elementId_0, "Stairs").GetAssociatedRailings();
		if (associatedRailings.Count == 0)
		{
			return;
		}
		using Transaction transaction = new Transaction(pgNcd6R6Icx, "HT Structural - Cập nhật lan can thang");
		transaction.Start();
		if (nativeStairOptions_0.RailingMode != NativeStairRailingMode.None)
		{
			dQZcdbDV0lS<RailingType>(nativeStairOptions_0.RailingTypeId, "Railing Type");
			foreach (ElementId item in associatedRailings)
			{
				if (pgNcd6R6Icx.GetElement(item) is Railing railing && railing.GetTypeId().bqynAg4Pog4() != nativeStairOptions_0.RailingTypeId.bqynAg4Pog4())
				{
					railing.ChangeTypeId(nativeStairOptions_0.RailingTypeId);
				}
			}
		}
		else
		{
			pgNcd6R6Icx.Delete(associatedRailings);
		}
		transaction.Commit();
	}

	private static void RC3cdDyDeH0(StairLayout stairLayout_0, StairsType stairsType_0)
	{
		double num = YJEcdwjoDkw(stairLayout_0.ActualRiserMm);
		double num2 = YJEcdwjoDkw(stairLayout_0.TreadMm);
		double num3 = YJEcdwjoDkw(stairLayout_0.StairWidthMm);
		if (stairsType_0.MaxRiserHeight <= 1E-09 || !(num > stairsType_0.MaxRiserHeight + 1E-09))
		{
			if (stairsType_0.MinTreadDepth <= 1E-09 || !(num2 + 1E-09 < stairsType_0.MinTreadDepth))
			{
				if (stairsType_0.MinRunWidth > 1E-09 && num3 + 1E-09 < stairsType_0.MinRunWidth)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Rộng vế {0:N1} mm nhỏ hơn giới hạn {1:N1} mm của Stairs Type.", stairLayout_0.StairWidthMm, EkXcdQKaqqx(stairsType_0.MinRunWidth)));
				}
				return;
			}
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Mặt bậc {0:N1} mm nhỏ hơn giới hạn {1:N1} mm của Stairs Type.", stairLayout_0.TreadMm, EkXcdQKaqqx(stairsType_0.MinTreadDepth)));
		}
		throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Cổ bậc {0:N1} mm vượt giới hạn {1:N1} mm của Stairs Type.", stairLayout_0.ActualRiserMm, EkXcdQKaqqx(stairsType_0.MaxRiserHeight)));
	}

	private T dQZcdbDV0lS<T>(ElementId elementId_0, string string_0) where T : Element
	{
		return ((!(elementId_0 == null)) ? (pgNcd6R6Icx.GetElement(elementId_0) as T) : null) ?? throw new InvalidOperationException(string_0 + " không còn tồn tại trong Project.");
	}

	private static XYZ Pf8cdBQLU5k(StairLayout stairLayout_0, StairPlanPoint stairPlanPoint_0, XYZ xyz_0)
	{
		XYZ point = new XYZ(YJEcdwjoDkw(stairPlanPoint_0.X), YJEcdwjoDkw(stairPlanPoint_0.Y), 0.0);
		XYZ xYZ = StairFamilyBuilder.qXscEYrdIQA(stairLayout_0).OfPoint(point);
		return new XYZ(xyz_0.X + xYZ.X, xyz_0.Y + xYZ.Y, 0.0);
	}

	private static StairPlanPoint Add(StairPlanPoint first, StairPlanPoint second)
	{
		return new StairPlanPoint(first.X + second.X, first.Y + second.Y);
	}

	private static StairPlanPoint IMncdGPoK38(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
	{
		return new StairPlanPoint(stairPlanPoint_0.X - stairPlanPoint_1.X, stairPlanPoint_0.Y - stairPlanPoint_1.Y);
	}

	private static StairPlanPoint L8ecdhtFLAV(StairPlanPoint stairPlanPoint_0, double double_0)
	{
		return new StairPlanPoint(stairPlanPoint_0.X * double_0, stairPlanPoint_0.Y * double_0);
	}

	private static double YJEcdwjoDkw(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	private static double EkXcdQKaqqx(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	internal static bool wbWWgLrLNrXRPxMKReiE()
	{
		return C805fDrLjIQ1XcsLfKva == null;
	}
}
