using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

internal sealed class StairViewSetCreator
{
	private sealed class SaMiGXhmNpaHyrH1WOC1
	{
		[CompilerGenerated]
		private StairPlanPoint FMBhmcuexKG;

		[CompilerGenerated]
		private StairPlanPoint DbyhmTduTNC;

		internal static object MWbFthyQxsFvhsvS8u33;

		public StairPlanPoint Start
		{
			[CompilerGenerated]
			get
			{
				return FMBhmcuexKG;
			}
			[CompilerGenerated]
			set
			{
				FMBhmcuexKG = value;
			}
		}

		public StairPlanPoint End
		{
			[CompilerGenerated]
			get
			{
				return DbyhmTduTNC;
			}
			[CompilerGenerated]
			set
			{
				DbyhmTduTNC = value;
			}
		}

		internal static bool GyEqCtyQm32hnOwCs5Sd()
		{
			return MWbFthyQxsFvhsvS8u33 == null;
		}
	}

	private sealed class btpMGHhm3gCd9c8OOOoK
	{
		[CompilerGenerated]
		private int R28hmZbPpK6;

		[CompilerGenerated]
		private StairPlanPoint nn6hmPb5Qqg;

		private static object MKReLmyQNMEva5PYjMwq;

		public int Number
		{
			[CompilerGenerated]
			get
			{
				return R28hmZbPpK6;
			}
			[CompilerGenerated]
			set
			{
				R28hmZbPpK6 = value;
			}
		}

		public StairPlanPoint Point
		{
			[CompilerGenerated]
			get
			{
				return nn6hmPb5Qqg;
			}
			[CompilerGenerated]
			set
			{
				nn6hmPb5Qqg = value;
			}
		}

		internal static bool nmXV1JyQcgINGnAwoMJJ()
		{
			return MKReLmyQNMEva5PYjMwq == null;
		}
	}

	private readonly Document uRhcpUfF1cU;

	private static object aYWJWgrLDCRSqKTUWVi9;

	public StairViewSetCreator(Document document_1)
	{
		uRhcpUfF1cU = document_1 ?? throw new ArgumentNullException("document");
	}

	public StairViewSetResult Create(Element stairElement, StairLayout suppliedLayout, StairViewCreationOptions options, XYZ nativeOrigin = null)
	{
		if (stairElement != null)
		{
			if (options != null)
			{
				if (string.Equals(uRhcpUfF1cU.Title, options.DocumentTitle, StringComparison.Ordinal))
				{
					FamilyInstance familyInstance = stairElement as FamilyInstance;
					Stairs stairs = stairElement as Stairs;
					if (familyInstance == null && stairs == null)
					{
						throw new InvalidOperationException("Đối tượng được chọn không phải HT Stair Family hoặc Native Revit Stair.");
					}
					StairLayout vhuFOwTVNoCaN7jEGYxK_ = suppliedLayout;
					if (familyInstance == null || StairDesignDataSerializer.jQEc40UXqlH(familyInstance.Symbol, out vhuFOwTVNoCaN7jEGYxK_, out var string_))
					{
						if (vhuFOwTVNoCaN7jEGYxK_ == null)
						{
							throw new InvalidOperationException("Không có dữ liệu bố trí cầu thang để tạo view.");
						}
						Level level = nROcdknMmMr(stairElement);
						if (level != null)
						{
							Transform transform = xsQcdolpLK0(familyInstance, vhuFOwTVNoCaN7jEGYxK_, nativeOrigin, level);
							List<SaMiGXhmNpaHyrH1WOC1> list = lbAcdaOjX94(vhuFOwTVNoCaN7jEGYxK_);
							if (list.Count == 0)
							{
								throw new InvalidOperationException("Không xác định được các vế thang để tạo mặt cắt.");
							}
							ViewFamilyType viewFamilyType_ = oiLcdAct08H(options.FloorPlanTypeId, ViewFamily.StructuralPlan, "Structural Plan Type");
							ViewFamilyType type = oiLcdAct08H(options.SectionTypeId, ViewFamily.Detail, "Detail View Type");
							StairViewSetResult stairViewSetResult2 = new StairViewSetResult();
							using TransactionGroup transactionGroup = new TransactionGroup(uRhcpUfF1cU, "HT Stair - Tạo bộ view cầu thang");
							transactionGroup.Start();
							try
							{
								using (Transaction transaction = new Transaction(uRhcpUfF1cU, "HT Stair - Tạo mặt bằng và mặt cắt"))
								{
									transaction.Start();
									ViewPlan viewPlan = oKCcd1as4TG(stairElement, vhuFOwTVNoCaN7jEGYxK_, level, viewFamilyType_, options);
									stairViewSetResult2.PlanViewId = viewPlan.Id;
									uRhcpUfF1cU.Regenerate();
									if (options.AddStepNumbers)
									{
										stairViewSetResult2.StepNumberCount = VNHcd7fYN1v(viewPlan, vhuFOwTVNoCaN7jEGYxK_, transform, level.Elevation, options);
									}
									if (options.AddStairPath)
									{
										stairViewSetResult2.PathSegmentCount = sb5cdOoLnw9(viewPlan, vhuFOwTVNoCaN7jEGYxK_, transform, level.Elevation, options);
									}
									for (int i = 0; i < list.Count; i++)
									{
										ViewSection viewSection = CreateSectionView(stairElement, vhuFOwTVNoCaN7jEGYxK_, list[i], i, transform, level, type, options);
										stairViewSetResult2.SectionViewIds.Add(viewSection.Id);
									}
									transaction.Commit();
								}
								transactionGroup.Assimilate();
								return stairViewSetResult2;
							}
							catch
							{
								if (transactionGroup.GetStatus() == TransactionStatus.Started)
								{
									transactionGroup.RollBack();
								}
								throw;
							}
						}
						throw new InvalidOperationException("Không xác định được Base Level của cầu thang.");
					}
					throw new InvalidOperationException(string_);
				}
				throw new InvalidOperationException("Project đang hoạt động đã thay đổi. Hãy đóng và mở lại cửa sổ thiết kế cầu thang.");
			}
			throw new ArgumentNullException("options");
		}
		throw new ArgumentNullException("stairElement");
	}

	private ViewPlan oKCcd1as4TG(Element element_0, StairLayout stairLayout_0, Level level_0, ViewFamilyType viewFamilyType_0, StairViewCreationOptions stairViewCreationOptions_0)
	{
		ViewPlan viewPlan = ViewPlan.Create(uRhcpUfF1cU, viewFamilyType_0.Id, level_0.Id);
		OQXcdFYG2rS(viewPlan, stairViewCreationOptions_0.PlanTemplateId, stairViewCreationOptions_0.PlanScale);
		viewPlan.Name = NwLcddkQL3Q(oRKcdpaD8Cj(stairViewCreationOptions_0.PlanNamePattern, element_0, level_0, 0));
		uRhcpUfF1cU.Regenerate();
		BoundingBoxXYZ boundingBoxXYZ_ = element_0.get_BoundingBox((View)null) ?? throw new InvalidOperationException("Không đọc được phạm vi hình học của cầu thang.");
		double num = orXcpHquTAq(stairViewCreationOptions_0.CropMarginMm);
		BoundingBoxXYZ cropBox = viewPlan.CropBox;
		List<XYZ> source = Enumerable.Select(selector: cropBox.Transform.Inverse.OfPoint, source: LdfcpVxm764(boundingBoxXYZ_)).ToList();
		cropBox.Min = new XYZ(source.Min((XYZ p) => p.X) - num, source.Min((XYZ p) => p.Y) - num, cropBox.Min.Z);
		cropBox.Max = new XYZ(source.Max((XYZ p) => p.X) + num, source.Max((XYZ p) => p.Y) + num, cropBox.Max.Z);
		viewPlan.CropBox = cropBox;
		viewPlan.CropBoxActive = true;
		viewPlan.CropBoxVisible = false;
		AVncdYLPO9K(viewPlan, level_0, stairLayout_0.FloorToFloorMm);
		return viewPlan;
	}

	private ViewSection CreateSectionView(Element stairElement, StairLayout layout, SaMiGXhmNpaHyrH1WOC1 flight, int index, Transform worldTransform, Level baseLevel, ViewFamilyType type, StairViewCreationOptions options)
	{
		double double_ = ((stairElement is FamilyInstance familyInstance) ? familyInstance.GetTransform().Origin.Z : baseLevel.Elevation);
		XYZ xYZ = nkxcpskhK4o(worldTransform, flight.Start, double_);
		XYZ xYZ2 = nkxcpskhK4o(worldTransform, flight.End, double_);
		XYZ xYZ3 = new XYZ(xYZ2.X - xYZ.X, xYZ2.Y - xYZ.Y, 0.0);
		if (xYZ3.GetLength() > 1E-09)
		{
			xYZ3 = xYZ3.Normalize();
			XYZ basisZ = XYZ.BasisZ;
			XYZ basisZ2 = xYZ3.CrossProduct(basisZ).Normalize();
			XYZ origin = (xYZ + xYZ2) * 0.5;
			double num = xYZ.DistanceTo(xYZ2);
			double num2 = orXcpHquTAq(options.CropMarginMm);
			double num3 = orXcpHquTAq(layout.FloorToFloorMm);
			double num4 = ((options.FarClipOffsetMm <= 0.0) ? orXcpHquTAq(Math.Max(layout.StairWidthMm, 800.0) + options.CropMarginMm * 2.0) : orXcpHquTAq(options.FarClipOffsetMm));
			Transform identity = Transform.Identity;
			identity.Origin = origin;
			identity.BasisX = xYZ3;
			identity.BasisY = basisZ;
			identity.BasisZ = basisZ2;
			BoundingBoxXYZ sectionBox = new BoundingBoxXYZ
			{
				Transform = identity,
				Min = new XYZ((0.0 - num) / 2.0 - num2, 0.0 - orXcpHquTAq(500.0), 0.0),
				Max = new XYZ(num / 2.0 + num2, num3 + orXcpHquTAq(900.0), num4)
			};
			ViewSection viewSection = ViewSection.CreateDetail(uRhcpUfF1cU, type.Id, sectionBox);
			OQXcdFYG2rS(viewSection, options.SectionTemplateId, options.SectionScale);
			viewSection.Name = NwLcddkQL3Q(oRKcdpaD8Cj(options.SectionNamePattern, stairElement, baseLevel, index + 1));
			viewSection.CropBoxActive = true;
			viewSection.CropBoxVisible = false;
			Parameter parameter = ((Element)viewSection).get_Parameter(BuiltInParameter.VIEWER_BOUND_OFFSET_FAR);
			if (parameter != null && !parameter.IsReadOnly)
			{
				try
				{
					parameter.Set(num4);
				}
				catch
				{
				}
			}
			return viewSection;
		}
		throw new InvalidOperationException("Vế thang có chiều dài bằng 0.");
	}

	private int VNHcd7fYN1v(ViewPlan viewPlan_0, StairLayout stairLayout_0, Transform transform_0, double double_0, StairViewCreationOptions stairViewCreationOptions_0)
	{
		ElementId elementId = ((stairViewCreationOptions_0?.TextTypeId != null && stairViewCreationOptions_0.TextTypeId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4()) ? stairViewCreationOptions_0.TextTypeId : uRhcpUfF1cU.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType));
		if (elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
		{
			double double_1 = stairViewCreationOptions_0?.TextOffsetMm ?? 0.0;
			List<btpMGHhm3gCd9c8OOOoK> list = qfCcdqdW4PT(stairLayout_0, double_1);
			TextNoteOptions options = new TextNoteOptions(elementId)
			{
				HorizontalAlignment = HorizontalTextAlignment.Center,
				VerticalAlignment = VerticalTextAlignment.Middle,
				Rotation = 0.0
			};
			foreach (btpMGHhm3gCd9c8OOOoK item in list)
			{
				XYZ position = nkxcpskhK4o(transform_0, item.Point, double_0);
				TextNote.Create(uRhcpUfF1cU, viewPlan_0.Id, position, item.Number.ToString(CultureInfo.InvariantCulture), options);
			}
			return list.Count;
		}
		throw new InvalidOperationException("Project không có Text Note Type để ghi số bậc.");
	}

	private int sb5cdOoLnw9(ViewPlan viewPlan_0, StairLayout stairLayout_0, Transform transform_0, double double_0, StairViewCreationOptions stairViewCreationOptions_0)
	{
		List<StairPlanPoint> list = eNmcdgW1C4q(stairLayout_0);
		if (list.Count >= 2)
		{
			int num = 0;
			GraphicsStyle graphicsStyle = null;
			if (stairViewCreationOptions_0?.PathLineStyleId != null && stairViewCreationOptions_0.PathLineStyleId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
			{
				try
				{
					graphicsStyle = uRhcpUfF1cU.GetElement(stairViewCreationOptions_0.PathLineStyleId) as GraphicsStyle;
				}
				catch
				{
				}
			}
			for (int i = 0; i < list.Count - 1; i++)
			{
				XYZ xYZ = nkxcpskhK4o(transform_0, list[i], double_0);
				XYZ xYZ2 = nkxcpskhK4o(transform_0, list[i + 1], double_0);
				if (!(xYZ.DistanceTo(xYZ2) > 1E-09))
				{
					continue;
				}
				DetailCurve detailCurve = uRhcpUfF1cU.Create.NewDetailCurve(viewPlan_0, Line.CreateBound(xYZ, xYZ2));
				if (graphicsStyle != null)
				{
					try
					{
						detailCurve.LineStyle = graphicsStyle;
					}
					catch
					{
					}
				}
				num++;
			}
			XYZ xYZ3 = nkxcpskhK4o(transform_0, list[list.Count - 1], double_0);
			XYZ xYZ4 = nkxcpskhK4o(transform_0, list[list.Count - 2], double_0);
			XYZ xYZ5 = (xYZ3 - xYZ4).Normalize();
			XYZ xYZ6 = XYZ.BasisZ.CrossProduct(xYZ5).Normalize();
			double num2 = orXcpHquTAq(180.0);
			XYZ xYZ7 = xYZ3 - xYZ5 * num2;
			DetailCurve detailCurve2 = uRhcpUfF1cU.Create.NewDetailCurve(viewPlan_0, Line.CreateBound(xYZ3, xYZ7 + xYZ6 * num2 * 0.45));
			DetailCurve detailCurve3 = uRhcpUfF1cU.Create.NewDetailCurve(viewPlan_0, Line.CreateBound(xYZ3, xYZ7 - xYZ6 * num2 * 0.45));
			if (graphicsStyle != null)
			{
				try
				{
					detailCurve2.LineStyle = graphicsStyle;
					detailCurve3.LineStyle = graphicsStyle;
				}
				catch
				{
				}
			}
			ElementId elementId = ((stairViewCreationOptions_0?.TextTypeId != null && stairViewCreationOptions_0.TextTypeId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4()) ? stairViewCreationOptions_0.TextTypeId : uRhcpUfF1cU.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType));
			if (elementId.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
			{
				TextNoteOptions options = new TextNoteOptions(elementId)
				{
					HorizontalAlignment = HorizontalTextAlignment.Center,
					VerticalAlignment = VerticalTextAlignment.Middle,
					Rotation = 0.0
				};
				TextNote.Create(uRhcpUfF1cU, viewPlan_0.Id, xYZ3 + xYZ6 * orXcpHquTAq(180.0), "LÊN", options);
			}
			return num + 2;
		}
		return 0;
	}

	private static List<btpMGHhm3gCd9c8OOOoK> qfCcdqdW4PT(StairLayout stairLayout_0, double double_0 = 0.0)
	{
		StairImportedPlan stairImportedPlan = KmZcd4UcVLO(stairLayout_0);
		if (stairImportedPlan == null)
		{
			List<btpMGHhm3gCd9c8OOOoK> list = new List<btpMGHhm3gCd9c8OOOoK>();
			{
				foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item in StairFootprintHelper.nmgcFznFOfo(stairLayout_0))
				{
					if (item.l87hx6lLV7q || item.W9chxQ7Wo2v <= 0)
					{
						continue;
					}
					for (int i = 0; i < item.W9chxQ7Wo2v; i++)
					{
						double num = item.Depth * ((double)i + 0.5) / (double)item.W9chxQ7Wo2v;
						double num2 = item.N2Hhxw1E94J.X + item.Direction.X * num;
						double num3 = item.N2Hhxw1E94J.Y + item.Direction.Y * num;
						if (!(Math.Abs(double_0) <= 0.0001))
						{
							num2 += (0.0 - item.Direction.Y) * double_0;
							num3 += item.Direction.X * double_0;
						}
						list.Add(new btpMGHhm3gCd9c8OOOoK
						{
							Number = item.KTxhx06ce8D + i,
							Point = new StairPlanPoint(num2, num3)
						});
					}
				}
				return list;
			}
		}
		List<btpMGHhm3gCd9c8OOOoK> list2 = new List<btpMGHhm3gCd9c8OOOoK>();
		int num4 = 1;
		for (int j = 0; j < stairImportedPlan.IntervalCount; j++)
		{
			if (!stairImportedPlan.IntervalHasRise(j))
			{
				continue;
			}
			StairPlanPoint stairPlanPoint = ((stairImportedPlan.GetIntervalPolygon(j).Count < 3) ? stairImportedPlan.Divisions[j].MidPoint : KsEcpn7gmRB(stairImportedPlan.GetIntervalPolygon(j)));
			if (!(Math.Abs(double_0) <= 0.0001) && j < stairImportedPlan.Divisions.Count)
			{
				StairPlanDivision stairPlanDivision = stairImportedPlan.Divisions[j];
				double num5 = stairPlanDivision.End.X - stairPlanDivision.Start.X;
				double num6 = stairPlanDivision.End.Y - stairPlanDivision.Start.Y;
				double num7 = Math.Sqrt(num5 * num5 + num6 * num6);
				if (num7 > 0.0001)
				{
					stairPlanPoint = new StairPlanPoint(stairPlanPoint.X + num5 / num7 * double_0, stairPlanPoint.Y + num6 / num7 * double_0);
				}
			}
			list2.Add(new btpMGHhm3gCd9c8OOOoK
			{
				Number = num4++,
				Point = stairPlanPoint
			});
		}
		return list2;
	}

	private static List<StairPlanPoint> eNmcdgW1C4q(StairLayout stairLayout_0)
	{
		StairImportedPlan stairImportedPlan = KmZcd4UcVLO(stairLayout_0);
		if (stairImportedPlan == null)
		{
			List<StairPlanPoint> list = new List<StairPlanPoint>();
			{
				foreach (StairFootprintHelper.XTEcbDhxh0e12LTdepbK item2 in StairFootprintHelper.nmgcFznFOfo(stairLayout_0))
				{
					StairPlanPoint stairPlanPoint = new StairPlanPoint(item2.N2Hhxw1E94J.X, item2.N2Hhxw1E94J.Y);
					StairPlanPoint item = new StairPlanPoint(item2.N2Hhxw1E94J.X + item2.Direction.X * item2.Depth, item2.N2Hhxw1E94J.Y + item2.Direction.Y * item2.Depth);
					if (list.Count == 0 || Distance(list[list.Count - 1], stairPlanPoint) > 1.0)
					{
						list.Add(stairPlanPoint);
					}
					list.Add(item);
				}
				return list;
			}
		}
		return stairImportedPlan.Divisions.Select((StairPlanDivision division) => division.MidPoint).ToList();
	}

	private static List<SaMiGXhmNpaHyrH1WOC1> lbAcdaOjX94(StairLayout stairLayout_0)
	{
		if (stairLayout_0.Preset != StairPreset.CustomDetailPlan)
		{
			return X5McdKkIaqd(stairLayout_0);
		}
		StairImportedPlan stairImportedPlan = KmZcd4UcVLO(stairLayout_0);
		if (stairImportedPlan == null)
		{
			return new List<SaMiGXhmNpaHyrH1WOC1>();
		}
		return rOQcdE77mlK(stairImportedPlan);
	}

	private static List<SaMiGXhmNpaHyrH1WOC1> X5McdKkIaqd(StairLayout stairLayout_0)
	{
		List<SaMiGXhmNpaHyrH1WOC1> list = new List<SaMiGXhmNpaHyrH1WOC1>();
		double stairWidthMm = stairLayout_0.StairWidthMm;
		double treadMm = stairLayout_0.TreadMm;
		double landingDepthMm = stairLayout_0.LandingDepthMm;
		double flightGapMm = stairLayout_0.FlightGapMm;
		IReadOnlyList<int> readOnlyList = stairLayout_0.RuATVT3QXrT();
		IReadOnlyList<int> readOnlyList2 = stairLayout_0.UWLTV370J76();
		if (readOnlyList.Count > 0)
		{
			_ = readOnlyList[0];
		}
		double num = (double)((readOnlyList2.Count > 0) ? readOnlyList2[0] : 0) * treadMm;
		if (stairLayout_0.Preset != StairPreset.Straight)
		{
			if (stairLayout_0.Preset != StairPreset.LShape)
			{
				if (stairLayout_0.Preset != StairPreset.LShapeWinder)
				{
					if (stairLayout_0.Preset != StairPreset.UShape)
					{
						if (stairLayout_0.Preset != StairPreset.ThreeFlightU)
						{
							if (stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)
							{
								ThreeFlightWinderStairGeometry threeFlightWinderStairGeometry2 = StairPresetGeometryBuilder.eNGcFlGicui(stairLayout_0);
								list.Add(new SaMiGXhmNpaHyrH1WOC1
								{
									Start = new StairPlanPoint(stairWidthMm / 2.0, 0.0),
									End = new StairPlanPoint(stairWidthMm / 2.0, num + stairWidthMm)
								});
								list.Add(new SaMiGXhmNpaHyrH1WOC1
								{
									Start = new StairPlanPoint(0.0, num + stairWidthMm / 2.0),
									End = new StairPlanPoint(2.0 * stairWidthMm + threeFlightWinderStairGeometry2.Flight2LengthMm, num + stairWidthMm / 2.0)
								});
								list.Add(new SaMiGXhmNpaHyrH1WOC1
								{
									Start = new StairPlanPoint(threeFlightWinderStairGeometry2.Flight3StartCenter.X, num + stairWidthMm),
									End = new StairPlanPoint(threeFlightWinderStairGeometry2.Flight3StartCenter.X, num - threeFlightWinderStairGeometry2.Flight3LengthMm)
								});
							}
						}
						else
						{
							ThreeFlightStairGeometry threeFlightStairGeometry2 = StairPresetGeometryBuilder.RCwcFMDoaBH(stairLayout_0);
							list.Add(new SaMiGXhmNpaHyrH1WOC1
							{
								Start = new StairPlanPoint(stairWidthMm / 2.0, 0.0),
								End = new StairPlanPoint(stairWidthMm / 2.0, num + threeFlightStairGeometry2.LandingSizeMm)
							});
							list.Add(new SaMiGXhmNpaHyrH1WOC1
							{
								Start = new StairPlanPoint(0.0, num + stairWidthMm / 2.0),
								End = new StairPlanPoint(2.0 * threeFlightStairGeometry2.LandingSizeMm + threeFlightStairGeometry2.Flight2LengthMm, num + stairWidthMm / 2.0)
							});
							list.Add(new SaMiGXhmNpaHyrH1WOC1
							{
								Start = new StairPlanPoint(threeFlightStairGeometry2.Flight3StartCenter.X, num + threeFlightStairGeometry2.LandingSizeMm),
								End = new StairPlanPoint(threeFlightStairGeometry2.Flight3StartCenter.X, num - threeFlightStairGeometry2.Flight3LengthMm)
							});
						}
					}
					else
					{
						double num2 = (double)((readOnlyList2.Count > 1) ? readOnlyList2[1] : 0) * treadMm;
						list.Add(new SaMiGXhmNpaHyrH1WOC1
						{
							Start = new StairPlanPoint(stairWidthMm / 2.0, 0.0),
							End = new StairPlanPoint(stairWidthMm / 2.0, num + landingDepthMm)
						});
						list.Add(new SaMiGXhmNpaHyrH1WOC1
						{
							Start = new StairPlanPoint(0.0, num + landingDepthMm / 2.0),
							End = new StairPlanPoint(2.0 * stairWidthMm + flightGapMm, num + landingDepthMm / 2.0)
						});
						list.Add(new SaMiGXhmNpaHyrH1WOC1
						{
							Start = new StairPlanPoint(stairWidthMm + flightGapMm + stairWidthMm / 2.0, num + landingDepthMm),
							End = new StairPlanPoint(stairWidthMm + flightGapMm + stairWidthMm / 2.0, num - num2)
						});
					}
				}
				else
				{
					TwoFlightStairGeometry twoFlightStairGeometry2 = StairPresetGeometryBuilder.iU6cFeeZVkJ(stairLayout_0);
					list.Add(new SaMiGXhmNpaHyrH1WOC1
					{
						Start = new StairPlanPoint(stairWidthMm / 2.0, 0.0),
						End = new StairPlanPoint(stairWidthMm / 2.0, num + stairWidthMm)
					});
					list.Add(new SaMiGXhmNpaHyrH1WOC1
					{
						Start = new StairPlanPoint(0.0, num + stairWidthMm / 2.0),
						End = new StairPlanPoint(stairWidthMm + twoFlightStairGeometry2.Flight2LengthMm, num + stairWidthMm / 2.0)
					});
				}
			}
			else
			{
				double num3 = Math.Max(stairWidthMm, landingDepthMm);
				double num4 = (double)((readOnlyList2.Count > 1) ? readOnlyList2[1] : 0) * treadMm;
				list.Add(new SaMiGXhmNpaHyrH1WOC1
				{
					Start = new StairPlanPoint(stairWidthMm / 2.0, 0.0),
					End = new StairPlanPoint(stairWidthMm / 2.0, num + num3)
				});
				list.Add(new SaMiGXhmNpaHyrH1WOC1
				{
					Start = new StairPlanPoint(0.0, num + stairWidthMm / 2.0),
					End = new StairPlanPoint(stairWidthMm + num4, num + stairWidthMm / 2.0)
				});
			}
		}
		else
		{
			list.Add(new SaMiGXhmNpaHyrH1WOC1
			{
				Start = new StairPlanPoint(stairWidthMm / 2.0, 0.0),
				End = new StairPlanPoint(stairWidthMm / 2.0, num + landingDepthMm)
			});
		}
		return list;
	}

	private static List<SaMiGXhmNpaHyrH1WOC1> rOQcdE77mlK(StairImportedPlan stairImportedPlan_0)
	{
		List<SaMiGXhmNpaHyrH1WOC1> list = new List<SaMiGXhmNpaHyrH1WOC1>();
		if (stairImportedPlan_0 == null || stairImportedPlan_0.IntervalCount == 0 || stairImportedPlan_0.Divisions.Count < 2)
		{
			return list;
		}
		List<Tuple<int, int>> list2 = new List<Tuple<int, int>>();
		int num = -1;
		XYZ xYZ = null;
		for (int i = 0; i < stairImportedPlan_0.IntervalCount; i++)
		{
			if (stairImportedPlan_0.IsLandingInterval(i) || stairImportedPlan_0.IsWinderInterval(i) || !stairImportedPlan_0.IntervalHasRise(i))
			{
				if (num >= 0)
				{
					list2.Add(Tuple.Create(num, i - 1));
					num = -1;
					xYZ = null;
				}
				continue;
			}
			StairPlanPoint midPoint = stairImportedPlan_0.Divisions[i].MidPoint;
			StairPlanPoint midPoint2 = stairImportedPlan_0.Divisions[i + 1].MidPoint;
			XYZ xYZ2 = new XYZ(midPoint2.X - midPoint.X, midPoint2.Y - midPoint.Y, 0.0);
			if (xYZ2.GetLength() <= 1.0)
			{
				continue;
			}
			xYZ2 = xYZ2.Normalize();
			if (num >= 0)
			{
				if (xYZ != null && xYZ.DotProduct(xYZ2) < 0.94)
				{
					list2.Add(Tuple.Create(num, i - 1));
					num = i;
					xYZ = xYZ2;
				}
			}
			else
			{
				num = i;
				xYZ = xYZ2;
			}
		}
		if (num >= 0)
		{
			list2.Add(Tuple.Create(num, stairImportedPlan_0.IntervalCount - 1));
		}
		foreach (Tuple<int, int> item3 in list2)
		{
			int item = item3.Item1;
			int item2 = item3.Item2;
			StairPlanPoint midPoint3 = stairImportedPlan_0.Divisions[item].MidPoint;
			StairPlanPoint midPoint4 = stairImportedPlan_0.Divisions[item2 + 1].MidPoint;
			XYZ xYZ3 = new XYZ(midPoint4.X - midPoint3.X, midPoint4.Y - midPoint3.Y, 0.0);
			if (xYZ3.GetLength() <= 1.0)
			{
				continue;
			}
			xYZ3 = xYZ3.Normalize();
			double num2 = 0.0;
			double num3 = (midPoint4.X - midPoint3.X) * xYZ3.X + (midPoint4.Y - midPoint3.Y) * xYZ3.Y;
			int num4 = item - 1;
			while (num4 >= 0 && (stairImportedPlan_0.IsLandingInterval(num4) || stairImportedPlan_0.IsWinderInterval(num4)))
			{
				IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(num4);
				if (intervalPolygon != null)
				{
					foreach (StairPlanPoint item4 in intervalPolygon)
					{
						double num5 = (item4.X - midPoint3.X) * xYZ3.X + (item4.Y - midPoint3.Y) * xYZ3.Y;
						if (num5 < num2)
						{
							num2 = num5;
						}
					}
				}
				num4--;
			}
			for (int j = item2 + 1; j < stairImportedPlan_0.IntervalCount && (stairImportedPlan_0.IsLandingInterval(j) || stairImportedPlan_0.IsWinderInterval(j)); j++)
			{
				IReadOnlyList<StairPlanPoint> intervalPolygon2 = stairImportedPlan_0.GetIntervalPolygon(j);
				if (intervalPolygon2 == null)
				{
					continue;
				}
				foreach (StairPlanPoint item5 in intervalPolygon2)
				{
					double num6 = (item5.X - midPoint3.X) * xYZ3.X + (item5.Y - midPoint3.Y) * xYZ3.Y;
					if (num6 > num3)
					{
						num3 = num6;
					}
				}
			}
			list.Add(new SaMiGXhmNpaHyrH1WOC1
			{
				Start = new StairPlanPoint(midPoint3.X + xYZ3.X * num2, midPoint3.Y + xYZ3.Y * num2),
				End = new StairPlanPoint(midPoint3.X + xYZ3.X * num3, midPoint3.Y + xYZ3.Y * num3)
			});
		}
		return list;
	}

	private static StairImportedPlan KmZcd4UcVLO(StairLayout stairLayout_0)
	{
		if (stairLayout_0.ImportedPlan == null || !stairLayout_0.ImportedPlan.IsValid)
		{
			if (stairLayout_0.Preset == StairPreset.LShapeWinder || stairLayout_0.Preset == StairPreset.ThreeFlightUWinder)
			{
				try
				{
					return StairLayoutPlanConverter.fL9cYU3EBmA(stairLayout_0);
				}
				catch
				{
					return null;
				}
			}
			return null;
		}
		return stairLayout_0.ImportedPlan;
	}

	private static Transform xsQcdolpLK0(Instance instance_0, StairLayout stairLayout_0, XYZ xyz_0, Level level_0)
	{
		Transform right = StairFamilyBuilder.qXscEYrdIQA(stairLayout_0);
		if (instance_0 != null)
		{
			return instance_0.GetTransform().Multiply(right);
		}
		if (xyz_0 == null)
		{
			throw new InvalidOperationException("Hãy tạo view ngay sau khi tạo Native Stair để giữ đúng điểm gốc.");
		}
		return Transform.CreateTranslation(new XYZ(xyz_0.X, xyz_0.Y, level_0.Elevation)).Multiply(right);
	}

	private Level nROcdknMmMr(Element element_0)
	{
		ElementId id = ElementId.InvalidElementId;
		object obj;
		if (element_0 is Stairs)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.STAIRS_BASE_LEVEL);
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter.AsElementId();
				if (obj != null)
				{
					goto IL_0034;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_0034;
		}
		if (element_0 is FamilyInstance familyInstance)
		{
			id = familyInstance.LevelId;
		}
		goto IL_0035;
		IL_0034:
		id = (ElementId)obj;
		goto IL_0035;
		IL_0035:
		if (!(uRhcpUfF1cU.GetElement(id) is Level result))
		{
			double bD0hmJRHchS = element_0.get_BoundingBox((View)null)?.Min.Z ?? 0.0;
			return (from Level item in new FilteredElementCollector(uRhcpUfF1cU).OfClass(typeof(Level))
				orderby Math.Abs(item.Elevation - bD0hmJRHchS)
				select item).FirstOrDefault();
		}
		return result;
	}

	private ViewFamilyType oiLcdAct08H(ElementId elementId_0, ViewFamily viewFamily_0, string string_0)
	{
		if (!(uRhcpUfF1cU.GetElement(elementId_0) is ViewFamilyType viewFamilyType) || viewFamilyType.ViewFamily != viewFamily_0)
		{
			throw new InvalidOperationException(string_0 + " không hợp lệ hoặc không còn tồn tại.");
		}
		return viewFamilyType;
	}

	private void OQXcdFYG2rS(View view_0, ElementId elementId_0, int int_0)
	{
		if (elementId_0 != null && elementId_0.bqynAg4Pog4() != ElementId.InvalidElementId.bqynAg4Pog4())
		{
			if (!(uRhcpUfF1cU.GetElement(elementId_0) is View { IsTemplate: not false } view))
			{
				throw new InvalidOperationException("View Template đã chọn không còn tồn tại.");
			}
			view_0.ViewTemplateId = view.Id;
		}
		try
		{
			view_0.Scale = Math.Max(1, int_0);
		}
		catch
		{
		}
	}

	private void AVncdYLPO9K(ViewPlan viewPlan_0, Level level_0, double double_0)
	{
		try
		{
			PlanViewRange viewRange = viewPlan_0.GetViewRange();
			Level level = (from Level level2 in new FilteredElementCollector(uRhcpUfF1cU).OfClass(typeof(Level))
				where level2.Elevation > level_0.Elevation + 1E-06
				orderby Math.Abs(level2.Elevation - level_0.Elevation - orXcpHquTAq(double_0))
				select level2).FirstOrDefault();
			viewRange.SetLevelId(PlanViewPlane.BottomClipPlane, level_0.Id);
			viewRange.SetOffset(PlanViewPlane.BottomClipPlane, 0.0 - orXcpHquTAq(150.0));
			viewRange.SetLevelId(PlanViewPlane.CutPlane, level_0.Id);
			viewRange.SetOffset(PlanViewPlane.CutPlane, orXcpHquTAq(1200.0));
			viewRange.SetLevelId(PlanViewPlane.ViewDepthPlane, level_0.Id);
			viewRange.SetOffset(PlanViewPlane.ViewDepthPlane, 0.0 - orXcpHquTAq(300.0));
			if (level == null)
			{
				viewRange.SetLevelId(PlanViewPlane.TopClipPlane, level_0.Id);
				viewRange.SetOffset(PlanViewPlane.TopClipPlane, orXcpHquTAq(double_0 + 300.0));
			}
			else
			{
				viewRange.SetLevelId(PlanViewPlane.TopClipPlane, level.Id);
				viewRange.SetOffset(PlanViewPlane.TopClipPlane, 0.0);
			}
			viewPlan_0.SetViewRange(viewRange);
		}
		catch
		{
		}
	}

	private string NwLcddkQL3Q(string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>(from View view in new FilteredElementCollector(uRhcpUfF1cU).OfClass(typeof(View))
			select view.Name, StringComparer.CurrentCultureIgnoreCase);
		string text = string_0;
		int num = 2;
		while (hashSet.Contains(text))
		{
			text = string_0 + "_" + num++.ToString("00", CultureInfo.InvariantCulture);
		}
		return text;
	}

	private static string oRKcdpaD8Cj(string string_0, Element element_0, Element element_1, int int_0)
	{
		string text;
		object obj;
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			text = string_0.Trim().Replace("{Stair}", xeWcdtXWI2R(element_0));
			if (element_1 != null)
			{
				obj = element_1.Name;
				if (obj != null)
				{
					goto IL_003a;
				}
			}
			else
			{
				obj = null;
			}
			obj = string.Empty;
			goto IL_003a;
		}
		throw new InvalidOperationException("Quy cách tên View không được để trống.");
		IL_003a:
		string text2 = y9ncdz3PP12(text.Replace("{Level}", (string?)obj).Replace("{Index2}", int_0.ToString("00", CultureInfo.InvariantCulture)).Replace("{Index:00}", int_0.ToString("00", CultureInfo.InvariantCulture))
			.Replace("{Index}", int_0.ToString(CultureInfo.InvariantCulture)));
		if (string.IsNullOrWhiteSpace(text2))
		{
			throw new InvalidOperationException("Quy cách tên View không tạo được tên hợp lệ.");
		}
		return text2;
	}

	private static string xeWcdtXWI2R(Element element_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		if (!(element_0 is FamilyInstance { Symbol: var symbol } familyInstance))
		{
			return element_0.Name + "_" + element_0.Id.bqynAg4Pog4().ToString(CultureInfo.InvariantCulture);
		}
		object obj;
		if (symbol == null)
		{
			obj = null;
		}
		else
		{
			obj = symbol.Name;
			if (obj != null)
			{
				goto IL_0076;
			}
		}
		obj = familyInstance.Name;
		goto IL_0076;
		IL_0076:
		return (string)obj;
	}

	private static string y9ncdz3PP12(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return "STAIR";
		}
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		string text = string_0.Trim();
		char[] array2 = array;
		foreach (char oldChar in array2)
		{
			text = text.Replace(oldChar, '_');
		}
		return text;
	}

	private static IEnumerable<XYZ> LdfcpVxm764(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		for (int x = 0; x < 2; x++)
		{
			for (int y = 0; y < 2; y++)
			{
				for (int z = 0; z < 2; z++)
				{
					yield return boundingBoxXYZ_0.Transform.OfPoint(new XYZ((x == 0) ? boundingBoxXYZ_0.Min.X : boundingBoxXYZ_0.Max.X, (y == 0) ? boundingBoxXYZ_0.Min.Y : boundingBoxXYZ_0.Max.Y, (z == 0) ? boundingBoxXYZ_0.Min.Z : boundingBoxXYZ_0.Max.Z));
				}
			}
		}
	}

	private static StairPlanPoint KsEcpn7gmRB(IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		return new StairPlanPoint(ireadOnlyList_0.Average((StairPlanPoint point) => point.X), ireadOnlyList_0.Average((StairPlanPoint point) => point.Y));
	}

	private static XYZ nkxcpskhK4o(Transform transform_0, StairPlanPoint stairPlanPoint_0, double double_0)
	{
		XYZ xYZ = transform_0.OfPoint(new XYZ(orXcpHquTAq(stairPlanPoint_0.X), orXcpHquTAq(stairPlanPoint_0.Y), 0.0));
		return new XYZ(xYZ.X, xYZ.Y, double_0);
	}

	private static double Distance(StairPlanPoint first, StairPlanPoint second)
	{
		double num = second.X - first.X;
		double num2 = second.Y - first.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static double orXcpHquTAq(double double_0)
	{
		return UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	internal static bool ioT8h5rLbrF147NARHh3()
	{
		return aYWJWgrLDCRSqKTUWVi9 == null;
	}
}
