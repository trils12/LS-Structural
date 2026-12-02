using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

public static class StairPlanImporter
{
	private sealed class Ojv7g3hl0Xwb40rdjViS
	{
		[CompilerGenerated]
		private readonly string orphl2a3DKb;

		[CompilerGenerated]
		private readonly XYZ wijhlfI7EBf;

		[CompilerGenerated]
		private readonly XYZ o7UhlI0lGAp;

		internal static object LFaOo1yB8prPwqCAfsgP;

		public string UniqueId
		{
			[CompilerGenerated]
			get
			{
				return orphl2a3DKb;
			}
		}

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return wijhlfI7EBf;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return o7UhlI0lGAp;
			}
		}

		public Ojv7g3hl0Xwb40rdjViS(string string_1, XYZ xyz_2, XYZ xyz_3)
		{
			orphl2a3DKb = string_1;
			wijhlfI7EBf = xyz_2;
			o7UhlI0lGAp = xyz_3;
		}

		internal static bool fNNBxPyB5mrpnLmuc2yR()
		{
			return LFaOo1yB8prPwqCAfsgP == null;
		}
	}

	private static object BA9cpgrUUXRpCZP88kYQ;

	public static StairImportedPlan xOqc485HdTW(Document document_0, Element element_0, IList<Reference> ilist_0, out string string_0)
	{
		if (document_0 != null)
		{
			if (element_0 != null)
			{
				if (ilist_0 == null || ilist_0.Count < 2)
				{
					throw new InvalidOperationException("Can chon it nhat hai Detail Line theo thu tu tu duoi len tren.");
				}
				List<Ojv7g3hl0Xwb40rdjViS> list = new List<Ojv7g3hl0Xwb40rdjViS>();
				List<Ojv7g3hl0Xwb40rdjViS> list2 = new List<Ojv7g3hl0Xwb40rdjViS>();
				HashSet<int> hashSet = new HashSet<int>();
				int num = 0;
				foreach (Reference item in ilist_0)
				{
					DetailCurve detailCurve = document_0.GetElement(item.ElementId) as DetailCurve;
					Curve curve = detailCurve?.GeometryCurve;
					if (detailCurve == null || curve == null)
					{
						continue;
					}
					if (detailCurve.OwnerViewId.bqynAg4Pog4() == element_0.Id.bqynAg4Pog4())
					{
						if (!hashSet.Add(detailCurve.Id.bqynAg4Pog4()))
						{
							continue;
						}
						if (!(curve is Line line))
						{
							IList<XYZ> list3 = curve.Tessellate();
							for (int i = 0; i + 1 < list3.Count; i++)
							{
								list2.Add(new Ojv7g3hl0Xwb40rdjViS(detailCurve.UniqueId, list3[i], list3[i + 1]));
							}
							num++;
							continue;
						}
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						if (UnitUtils.ConvertFromInternalUnits(endPoint.DistanceTo(endPoint2), UnitTypeId.Millimeters) >= 150.0)
						{
							list.Add(new Ojv7g3hl0Xwb40rdjViS(detailCurve.UniqueId, endPoint, endPoint2));
							list2.Add(new Ojv7g3hl0Xwb40rdjViS(detailCurve.UniqueId, endPoint, endPoint2));
							continue;
						}
						throw new InvalidOperationException("Co Detail Line ngan hon 150 mm. Hay bo duong phu va chon lai cac duong chia bac.");
					}
					throw new InvalidOperationException("Tat ca Detail Line phai nam trong View mat bang dang mo.");
				}
				if (list.Count >= 2)
				{
					XYZ xYZ = (list[0].Start + list[0].End) / 2.0;
					StairImportedPlan stairImportedPlan = new StairImportedPlan
					{
						SourceDocumentTitle = document_0.Title,
						SourceViewUniqueId = element_0.UniqueId,
						SourceOriginXInternal = xYZ.X,
						SourceOriginYInternal = xYZ.Y,
						SourceOriginZInternal = xYZ.Z
					};
					StairPlanDivision stairPlanDivision = null;
					foreach (Ojv7g3hl0Xwb40rdjViS item2 in list)
					{
						StairPlanDivision stairPlanDivision2 = uVec455LB6H(item2, xYZ);
						if (stairPlanDivision != null)
						{
							double num2 = Distance(stairPlanDivision.Start, stairPlanDivision2.Start) + Distance(stairPlanDivision.End, stairPlanDivision2.End);
							if (!(Distance(stairPlanDivision.Start, stairPlanDivision2.End) + Distance(stairPlanDivision.End, stairPlanDivision2.Start) >= num2))
							{
								DOdco3F8yoW(stairPlanDivision2);
							}
						}
						else if (stairPlanDivision2.Start.X > stairPlanDivision2.End.X)
						{
							DOdco3F8yoW(stairPlanDivision2);
						}
						stairImportedPlan.Divisions.Add(stairPlanDivision2);
						stairPlanDivision = stairPlanDivision2;
					}
					stairImportedPlan.RawProfile = MuYcocuGs23(list2, xYZ);
					cMrc4uZhqQF(stairImportedPlan);
					PBrc4zmbJD1(stairImportedPlan);
					tG3c41hhoLS(stairImportedPlan);
					string_0 = $"Da doc {stairImportedPlan.Divisions.Count} duong chia, tao {stairImportedPlan.RiserCount} bac, uoc tinh {stairImportedPlan.EstimateFlightCount()} ve. Cac duong phai duoc chon dung thu tu tu duoi len tren.";
					return stairImportedPlan;
				}
				throw new InvalidOperationException("Khong doc duoc du hai Detail Line dang thang de lam duong chia bac. Duong cong chi dung lam bien, khong lam duoc duong chia bac.");
			}
			throw new ArgumentNullException("view");
		}
		throw new ArgumentNullException("document");
	}

	private static StairPlanDivision uVec455LB6H(Ojv7g3hl0Xwb40rdjViS ojv7g3hl0Xwb40rdjViS_0, XYZ xyz_0)
	{
		XYZ xYZ = ojv7g3hl0Xwb40rdjViS_0.Start - xyz_0;
		XYZ xYZ2 = ojv7g3hl0Xwb40rdjViS_0.End - xyz_0;
		return new StairPlanDivision
		{
			Start = new StairPlanPoint(MQXcoZSwB82(xYZ.X), MQXcoZSwB82(xYZ.Y)),
			End = new StairPlanPoint(MQXcoZSwB82(xYZ2.X), MQXcoZSwB82(xYZ2.Y)),
			SourceUniqueId = ojv7g3hl0Xwb40rdjViS_0.UniqueId
		};
	}

	private static void cMrc4uZhqQF(StairImportedPlan stairImportedPlan_0)
	{
		double num = stairImportedPlan_0.TypicalWidthMm();
		int num2 = 0;
		while (true)
		{
			if (num2 < stairImportedPlan_0.IntervalCount)
			{
				if (stairImportedPlan_0.GetIntervalPolygon(num2).Count >= 3)
				{
					double intervalRunMm = stairImportedPlan_0.GetIntervalRunMm(num2);
					if (intervalRunMm >= 5.0)
					{
						if (!(intervalRunMm <= num * 4.0))
						{
							break;
						}
						num2++;
						continue;
					}
					throw new InvalidOperationException($"Hai duong chia tai vi tri {num2 + 1}-{num2 + 2} bi trung nhau.");
				}
				throw new InvalidOperationException($"Hai duong chia tai vi tri {num2 + 1}-{num2 + 2} tao bien suy bien.");
			}
			return;
		}
		throw new InvalidOperationException($"Khoang cach giua duong {num2 + 1} va {num2 + 2} qua lon. Kiem tra lai thu tu chon.");
	}

	private static void tG3c41hhoLS(StairImportedPlan stairImportedPlan_0)
	{
		List<double> list = new List<double>();
		for (int i = 0; i < stairImportedPlan_0.IntervalCount; i++)
		{
			list.Add(stairImportedPlan_0.GetIntervalRunMm(i));
		}
		List<double> list2 = list.OrderBy((double value) => value).ToList();
		double num = list2[Math.Max(0, (list2.Count - 1) / 2)];
		double num2 = Math.Max(num * 1.7, num + 250.0);
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if ((!(list[num3] < num2) || V0bcoVFcMdb(stairImportedPlan_0, num3)) && (stairImportedPlan_0.WinderIntervalIndices == null || !stairImportedPlan_0.WinderIntervalIndices.Contains(num3)))
			{
				stairImportedPlan_0.LandingIntervalIndices.Add(num3);
			}
		}
	}

	public static bool cPsc47j0ybV(StairImportedPlan stairImportedPlan_0, out string string_0)
	{
		string_0 = string.Empty;
		StairRawProfile stairRawProfile = stairImportedPlan_0?.RawProfile;
		if (stairRawProfile == null || !stairRawProfile.IsValid)
		{
			string_0 = "Chua co profile goc de nhan dien lai.";
			return false;
		}
		List<StairRawProfileSegment> list = stairRawProfile.Segments.Where((StairRawProfileSegment segment) => segment.Kind == StairRawProfileKind.Riser).ToList();
		if (list.Count < 2)
		{
			string_0 = $"Can it nhat hai duong Riser, hien co {list.Count}. " + "Hay gan loai Riser cho cac duong chia bac roi nhan dien lai.";
			return false;
		}
		List<StairPlanPoint> list2 = W7bcolfMmsK(stairRawProfile);
		List<StairRawProfileSegment> list3 = SNBcoMHlyah(list, list2);
		List<StairPlanDivision> list4 = new List<StairPlanDivision>();
		StairPlanDivision stairPlanDivision = null;
		for (int num = 0; num < list3.Count; num++)
		{
			StairRawProfileSegment stairRawProfileSegment = list3[num];
			StairPlanDivision stairPlanDivision2 = new StairPlanDivision
			{
				Start = new StairPlanPoint(stairRawProfileSegment.Start.X, stairRawProfileSegment.Start.Y),
				End = new StairPlanPoint(stairRawProfileSegment.End.X, stairRawProfileSegment.End.Y),
				SourceUniqueId = stairRawProfileSegment.SourceUniqueId,
				ElevationMm = ((stairImportedPlan_0.SourceKind == StairImportedPlanSource.RevitStair && !(stairImportedPlan_0.SourceActualRiserMm <= 0.0)) ? new double?((double)num * stairImportedPlan_0.SourceActualRiserMm) : ((double?)null))
			};
			if (stairPlanDivision != null)
			{
				double num2 = Distance(stairPlanDivision.Start, stairPlanDivision2.Start) + Distance(stairPlanDivision.End, stairPlanDivision2.End);
				if (!(Distance(stairPlanDivision.Start, stairPlanDivision2.End) + Distance(stairPlanDivision.End, stairPlanDivision2.Start) >= num2))
				{
					DOdco3F8yoW(stairPlanDivision2);
				}
			}
			else if (stairPlanDivision2.Start.X > stairPlanDivision2.End.X)
			{
				DOdco3F8yoW(stairPlanDivision2);
			}
			list4.Add(stairPlanDivision2);
			stairPlanDivision = stairPlanDivision2;
		}
		stairImportedPlan_0.SourceOriginXInternal = stairRawProfile.SourceOriginXInternal;
		stairImportedPlan_0.SourceOriginYInternal = stairRawProfile.SourceOriginYInternal;
		if (stairImportedPlan_0.SourceKind == StairImportedPlanSource.RevitStair)
		{
			stairImportedPlan_0.SourceOriginZInternal = stairRawProfile.SourceOriginZInternal;
		}
		stairImportedPlan_0.Divisions = list4;
		stairImportedPlan_0.IntervalPolygons = svdc4A3BVfK(stairRawProfile, list4, stairImportedPlan_0.SourceKind == StairImportedPlanSource.RevitStair, out var int_, out var string_1);
		stairImportedPlan_0.LandingIntervalIndices = new List<int>();
		stairImportedPlan_0.WinderIntervalIndices = new List<int>();
		stairImportedPlan_0.CurvedIntervalIndices = new List<int>();
		stairImportedPlan_0.ClearIntervalRoles();
		PBrc4zmbJD1(stairImportedPlan_0);
		tG3c41hhoLS(stairImportedPlan_0);
		int value = O2icon8w1Lk(stairRawProfile, stairImportedPlan_0);
		stairImportedPlan_0.TransitionIntervalCount = stairImportedPlan_0.WinderIntervalIndices.Count;
		if (stairImportedPlan_0.SourceKind == StairImportedPlanSource.RevitStair && stairImportedPlan_0.SourceActualRiserMm > 0.0 && stairImportedPlan_0.Divisions.Count >= 2 && stairImportedPlan_0.LandingIntervalIndices.Count > 0 && stairImportedPlan_0.IntervalCount - stairImportedPlan_0.LandingIntervalIndices.Count == stairImportedPlan_0.SourceActualRiserCount)
		{
			double num3 = 0.0;
			stairImportedPlan_0.Divisions[0].ElevationMm = 0.0;
			for (int num4 = 0; num4 < stairImportedPlan_0.IntervalCount; num4++)
			{
				if (!stairImportedPlan_0.LandingIntervalIndices.Contains(num4))
				{
					num3 += stairImportedPlan_0.SourceActualRiserMm;
				}
				stairImportedPlan_0.Divisions[num4 + 1].ElevationMm = num3;
			}
		}
		string_0 = $"Da nhan dien lai tu {list.Count} duong Riser: {stairImportedPlan_0.IntervalCount} khoang, {stairImportedPlan_0.LandingIntervalIndices.Count} chieu nghi ({value} lay dung vong kin da gan), {stairImportedPlan_0.WinderIntervalIndices.Count} bac re quat, {int_} o cat theo Bien Run." + ((list2.Count < 2) ? " Chua co Stair Path nen giu thu tu pick - gan Stair Path de sap dung thu tu." : " Da sap thu tu theo Stair Path.") + ((!string.IsNullOrEmpty(string_1)) ? (" " + string_1) : string.Empty) + ((int_ != 0) ? string.Empty : " O dang la tu giac noi hai Riser nen goc queo bi cat cheo, chua dung bien dang chieu nghi.");
		return true;
	}

	public static bool RQ6c4OF0fJT(StairRawProfile stairRawProfile_0, IReadOnlyCollection<string> ireadOnlyCollection_0, out string string_0)
	{
		string_0 = string.Empty;
		if (stairRawProfile_0?.Segments == null || ireadOnlyCollection_0 == null || ireadOnlyCollection_0.Count == 0)
		{
			string_0 = "Chua chon canh Bien Run can sua goc.";
			return false;
		}
		List<StairRawProfileSegment> list = stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) => ireadOnlyCollection_0.Contains(segment.Id) && segment.Kind == StairRawProfileKind.RunBoundary).ToList();
		if (list.Count != 0)
		{
			int num = 0;
			foreach (StairRawProfileSegment bq2hloo9p07 in list)
			{
				List<StairRawProfileSegment> list2 = stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) => segment.Kind == StairRawProfileKind.RunBoundary).ToList();
				StairRawProfileSegment stairRawProfileSegment = (from segment in list2
					where segment != bq2hloo9p07
					orderby segment.LengthMm descending
					select segment).FirstOrDefault();
				if (stairRawProfileSegment != null && EWtc44blRds(stairRawProfileSegment.Start, stairRawProfileSegment.End, out var double_, out var double_2))
				{
					StairRawProfileSegment stairRawProfileSegment2 = J5lc4q1RG3S(list2, bq2hloo9p07, bq2hloo9p07.Start, double_, double_2);
					StairRawProfileSegment stairRawProfileSegment3 = J5lc4q1RG3S(list2, bq2hloo9p07, bq2hloo9p07.End, double_, double_2);
					if (stairRawProfileSegment2 != null && stairRawProfileSegment3 != null && stairRawProfileSegment2 != stairRawProfileSegment3 && AeMc4g4T25n(stairRawProfileSegment2, bq2hloo9p07.Start, out var double_3, out var double_4) && AeMc4g4T25n(stairRawProfileSegment3, bq2hloo9p07.End, out var double_5, out var double_6) && xJsc4aG2Kdx(bq2hloo9p07, stairRawProfileSegment2, double_3, double_4, stairRawProfileSegment3, double_5, double_6, out var stairPlanPoint_))
					{
						stairRawProfile_0.Segments.Remove(bq2hloo9p07);
						stairRawProfile_0.Segments.Add(V6dc4on8cQd(bq2hloo9p07, bq2hloo9p07.Start, stairPlanPoint_, 0));
						stairRawProfile_0.Segments.Add(V6dc4on8cQd(bq2hloo9p07, stairPlanPoint_, bq2hloo9p07.End, 1));
						num++;
					}
				}
			}
			HF5c4kRBYmf(stairRawProfile_0);
			string_0 = ((num <= 0) ? "Khong tim duoc hai bien ke phu hop. Hay chi chon dung canh cheo can bo vat." : $"Da sua {num} canh vat thanh goc vuong. Bam Dung lai de cap nhat ket qua.");
			return num > 0;
		}
		string_0 = "Duong da chon khong phai Bien Run.";
		return false;
	}

	private static StairRawProfileSegment J5lc4q1RG3S(IEnumerable<StairRawProfileSegment> ienumerable_0, StairRawProfileSegment stairRawProfileSegment_0, StairPlanPoint stairPlanPoint_0, double double_0, double double_1)
	{
		return (from segment in ienumerable_0.Where((StairRawProfileSegment segment) =>
			{
				if (segment == stairRawProfileSegment_0)
				{
					return false;
				}
				return !(Distance(segment.Start, stairPlanPoint_0) > 25.0) || Distance(segment.End, stairPlanPoint_0) <= 25.0;
			}).Where((StairRawProfileSegment segment) =>
			{
				if (!EWtc44blRds(segment.Start, segment.End, out var double_2, out var double_3))
				{
					return false;
				}
				return !(Math.Abs(double_2 * double_0 + double_3 * double_1) > 0.12) || Math.Abs(double_2 * double_0 + double_3 * double_1) >= 0.88;
			})
			orderby segment.LengthMm descending
			select segment).FirstOrDefault();
	}

	private static bool AeMc4g4T25n(StairRawProfileSegment stairRawProfileSegment_0, StairPlanPoint stairPlanPoint_0, out double double_0, out double double_1)
	{
		StairPlanPoint stairPlanPoint_1 = ((Distance(stairRawProfileSegment_0.Start, stairPlanPoint_0) > Distance(stairRawProfileSegment_0.End, stairPlanPoint_0)) ? stairRawProfileSegment_0.Start : stairRawProfileSegment_0.End);
		return EWtc44blRds(stairPlanPoint_0, stairPlanPoint_1, out double_0, out double_1);
	}

	private static bool xJsc4aG2Kdx(StairRawProfileSegment stairRawProfileSegment_0, StairRawProfileSegment stairRawProfileSegment_1, double double_0, double double_1, StairRawProfileSegment stairRawProfileSegment_2, double double_2, double double_3, out StairPlanPoint stairPlanPoint_0)
	{
		stairPlanPoint_0 = null;
		double num = double_0 * double_3 - double_1 * double_2;
		if (Math.Abs(num) <= 0.1)
		{
			if (Math.Abs(double_0 * double_2 + double_1 * double_3) >= 0.95)
			{
				StairPlanPoint stairPlanPoint = lM5c4K8PSTg(stairRawProfileSegment_0.Start, stairRawProfileSegment_0.End, double_2, double_3);
				StairPlanPoint stairPlanPoint2 = lM5c4K8PSTg(stairRawProfileSegment_0.End, stairRawProfileSegment_0.Start, double_0, double_1);
				double num2 = Math.Min(Distance(stairPlanPoint, stairRawProfileSegment_2.Start), Distance(stairPlanPoint, stairRawProfileSegment_2.End));
				double num3 = Math.Min(Distance(stairPlanPoint2, stairRawProfileSegment_1.Start), Distance(stairPlanPoint2, stairRawProfileSegment_1.End));
				stairPlanPoint_0 = ((num2 > num3) ? stairPlanPoint2 : stairPlanPoint);
				return a0ac4EfpblK(stairRawProfileSegment_0, stairPlanPoint_0);
			}
			return false;
		}
		double num4 = stairRawProfileSegment_0.End.X - stairRawProfileSegment_0.Start.X;
		double num5 = stairRawProfileSegment_0.End.Y - stairRawProfileSegment_0.Start.Y;
		double num6 = (num4 * double_3 - num5 * double_2) / num;
		stairPlanPoint_0 = new StairPlanPoint(stairRawProfileSegment_0.Start.X + num6 * double_0, stairRawProfileSegment_0.Start.Y + num6 * double_1);
		return a0ac4EfpblK(stairRawProfileSegment_0, stairPlanPoint_0);
	}

	private static StairPlanPoint lM5c4K8PSTg(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, double double_0, double double_1)
	{
		double num = (stairPlanPoint_0.X - stairPlanPoint_1.X) * double_0 + (stairPlanPoint_0.Y - stairPlanPoint_1.Y) * double_1;
		return new StairPlanPoint(stairPlanPoint_1.X + num * double_0, stairPlanPoint_1.Y + num * double_1);
	}

	private static bool a0ac4EfpblK(StairRawProfileSegment stairRawProfileSegment_0, StairPlanPoint stairPlanPoint_0)
	{
		double num = Math.Max(200.0, stairRawProfileSegment_0.LengthMm * 2.5);
		if (Distance(stairRawProfileSegment_0.Start, stairPlanPoint_0) <= 1.0 || !(Distance(stairRawProfileSegment_0.End, stairPlanPoint_0) > 1.0) || !(Distance(stairRawProfileSegment_0.Start, stairPlanPoint_0) <= num))
		{
			return false;
		}
		return Distance(stairRawProfileSegment_0.End, stairPlanPoint_0) <= num;
	}

	private static bool EWtc44blRds(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, out double double_0, out double double_1)
	{
		double_0 = stairPlanPoint_1.X - stairPlanPoint_0.X;
		double_1 = stairPlanPoint_1.Y - stairPlanPoint_0.Y;
		double num = Math.Sqrt(double_0 * double_0 + double_1 * double_1);
		if (num > 1E-06)
		{
			double_0 /= num;
			double_1 /= num;
			return true;
		}
		return false;
	}

	private static StairRawProfileSegment V6dc4on8cQd(StairRawProfileSegment stairRawProfileSegment_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, int int_0)
	{
		return new StairRawProfileSegment
		{
			SourceUniqueId = $"{stairRawProfileSegment_0.SourceUniqueId}|manual-corner|{int_0}",
			SourceRunUniqueId = stairRawProfileSegment_0.SourceRunUniqueId,
			OriginalKind = StairRawProfileKind.RunBoundary,
			Kind = StairRawProfileKind.RunBoundary,
			Start = new StairPlanPoint(stairPlanPoint_0.X, stairPlanPoint_0.Y),
			End = new StairPlanPoint(stairPlanPoint_1.X, stairPlanPoint_1.Y)
		};
	}

	private static void HF5c4kRBYmf(StairRawProfile stairRawProfile_0)
	{
		List<StairRawProfileSegment> list = new List<StairRawProfileSegment>();
		foreach (StairRawProfileSegment UDkhl8ABDWj in stairRawProfile_0.Segments)
		{
			if (UDkhl8ABDWj.Kind != StairRawProfileKind.RunBoundary || !list.Any((StairRawProfileSegment existing) =>
			{
				if (existing.Kind != StairRawProfileKind.RunBoundary)
				{
					return false;
				}
				if (!(Distance(existing.Start, UDkhl8ABDWj.Start) > 1.0) && Distance(existing.End, UDkhl8ABDWj.End) <= 1.0)
				{
					return true;
				}
				return !(Distance(existing.Start, UDkhl8ABDWj.End) > 1.0) && Distance(existing.End, UDkhl8ABDWj.Start) <= 1.0;
			}))
			{
				list.Add(UDkhl8ABDWj);
			}
		}
		stairRawProfile_0.Segments = list;
	}

	private static List<StairPlanPolygon> svdc4A3BVfK(StairRawProfile stairRawProfile_0, IList<StairPlanDivision> ilist_0, bool bool_0, out int int_0, out string string_0)
	{
		int_0 = 0;
		List<StairPlanPolygon> list = new List<StairPlanPolygon>();
		int num = Math.Max(0, ilist_0.Count - 1);
		for (int i = 0; i < num; i++)
		{
			list.Add(new StairPlanPolygon());
		}
		List<StairPlanPoint> list2 = aUucoUDd2Pm(stairRawProfile_0, out string_0);
		if (list2.Count >= 3)
		{
			if (!bool_0 || !IV9c4FYWDbd(list2, ilist_0, out var list_))
			{
				List<XYZ> list3 = list2.Select(aNNcoiu46qJ).ToList();
				for (int j = 0; j < num; j++)
				{
					XYZ xYZ = iqlcoCosKSm(ilist_0, j, -1);
					XYZ xYZ2 = iqlcoCosKSm(ilist_0, j + 1, 1);
					if (xYZ != null && xYZ2 != null)
					{
						List<XYZ> list4;
						if (bool_0 && num == 1)
						{
							list4 = new List<XYZ>(list3);
						}
						else if (bool_0 && j == 0)
						{
							list4 = RevitStairPlanReader.Foickx3pSVi(list3, aNNcoiu46qJ(ilist_0[j + 1].Start), aNNcoiu46qJ(ilist_0[j + 1].End), xYZ2, bool_0: false);
						}
						else
						{
							list4 = ((bool_0 && j == num - 1) ? RevitStairPlanReader.Foickx3pSVi(list3, aNNcoiu46qJ(ilist_0[j].Start), aNNcoiu46qJ(ilist_0[j].End), xYZ, bool_0: true) : RevitStairPlanReader.VD2ck9clsOV(list3, aNNcoiu46qJ(ilist_0[j].Start), aNNcoiu46qJ(ilist_0[j].End), aNNcoiu46qJ(ilist_0[j + 1].Start), aNNcoiu46qJ(ilist_0[j + 1].End), xYZ, xYZ2));
						}
						if (list4.Count >= 3)
						{
							list[j] = new StairPlanPolygon
							{
								Points = list4.Select(c73coe5g9Lm).ToList()
							};
							int_0++;
						}
					}
				}
				return list;
			}
			int_0 = Enumerable.Count(list_, (StairPlanPolygon polygon) => polygon.IsValid);
			string_0 += " Da chia tuan tu tren Boundary goc; khong tao lai bien ngoai.";
			return list_;
		}
		return list;
	}

	private static bool IV9c4FYWDbd(IList<StairPlanPoint> ilist_0, IList<StairPlanDivision> ilist_1, out List<StairPlanPolygon> list_0)
	{
		list_0 = new List<StairPlanPolygon>();
		int num = Math.Max(0, ilist_1.Count - 1);
		if (ilist_0 == null || ilist_0.Count < 3 || num == 0)
		{
			return false;
		}
		List<StairPlanPoint> list = gnFc4p8B6G9(ilist_0);
		if (list.Count >= 3)
		{
			for (int i = 0; i < num - 1; i++)
			{
				StairPlanDivision stairPlanDivision = ilist_1[i + 1];
				StairPlanPoint midPoint = ilist_1[i].MidPoint;
				StairPlanPoint midPoint2 = stairPlanDivision.MidPoint;
				StairPlanPoint stairPlanPoint_ = new StairPlanPoint((midPoint.X + midPoint2.X) / 2.0, (midPoint.Y + midPoint2.Y) / 2.0);
				double num2 = GgTc4tBPR6O(stairPlanDivision.Start, stairPlanDivision.End, stairPlanPoint_);
				if (!(Math.Abs(num2) > 0.5))
				{
					num2 = GgTc4tBPR6O(stairPlanDivision.Start, stairPlanDivision.End, midPoint);
				}
				if (Math.Abs(num2) > 0.5)
				{
					bool flag = num2 > 0.0;
					List<StairPlanPoint> list2 = aWSc4doS9Mf(list, stairPlanDivision.Start, stairPlanDivision.End, flag);
					List<StairPlanPoint> list3 = aWSc4doS9Mf(list, stairPlanDivision.Start, stairPlanDivision.End, !flag);
					if (list2.Count < 3 || list3.Count < 3)
					{
						return false;
					}
					if (Okpc4YRx1k2(list2, ilist_1[i], stairPlanDivision))
					{
						list_0.Add(new StairPlanPolygon
						{
							Points = list2
						});
						list = list3;
						continue;
					}
					return false;
				}
				return false;
			}
			if (list.Count >= 3)
			{
				if (Okpc4YRx1k2(list, ilist_1[num - 1], ilist_1[num]))
				{
					list_0.Add(new StairPlanPolygon
					{
						Points = list
					});
					if (list_0.Count != num)
					{
						return false;
					}
					return list_0.All((StairPlanPolygon polygon) => polygon.IsValid);
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool Okpc4YRx1k2(IList<StairPlanPoint> ilist_0, StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1)
	{
		if (ilist_0 == null || ilist_0.Count < 3 || stairPlanDivision_0 == null || stairPlanDivision_1 == null)
		{
			return false;
		}
		double val = Math.Max(stairPlanDivision_0.LengthMm, 400.0);
		double val2 = Math.Max(stairPlanDivision_1.LengthMm, 400.0);
		double num = Distance(stairPlanDivision_0.MidPoint, stairPlanDivision_1.MidPoint);
		double num2 = Math.Max(val, val2);
		double num3 = Math.Max(num2 * 1.15, 400.0);
		double num4 = Math.Min(Math.Min(stairPlanDivision_0.Start.X, stairPlanDivision_0.End.X), Math.Min(stairPlanDivision_1.Start.X, stairPlanDivision_1.End.X)) - num3;
		double num5 = Math.Max(Math.Max(stairPlanDivision_0.Start.X, stairPlanDivision_0.End.X), Math.Max(stairPlanDivision_1.Start.X, stairPlanDivision_1.End.X)) + num3;
		double num6 = Math.Min(Math.Min(stairPlanDivision_0.Start.Y, stairPlanDivision_0.End.Y), Math.Min(stairPlanDivision_1.Start.Y, stairPlanDivision_1.End.Y)) - num3;
		double num7 = Math.Max(Math.Max(stairPlanDivision_0.Start.Y, stairPlanDivision_0.End.Y), Math.Max(stairPlanDivision_1.Start.Y, stairPlanDivision_1.End.Y)) + num3;
		foreach (StairPlanPoint item in ilist_0)
		{
			if (!(item.X >= num4) || item.X > num5 || item.Y < num6 || item.Y > num7)
			{
				return false;
			}
		}
		double num8 = Math.Abs(StairImportedPlan.SignedArea(ilist_0.ToList()));
		if (num8 <= 1.0)
		{
			return false;
		}
		return num8 <= num2 * (num2 + num) * 2.2;
	}

	private static List<StairPlanPoint> aWSc4doS9Mf(IList<StairPlanPoint> ilist_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, bool bool_0)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return list;
		}
		StairPlanPoint stairPlanPoint = ilist_0[ilist_0.Count - 1];
		double num = GgTc4tBPR6O(stairPlanPoint_0, stairPlanPoint_1, stairPlanPoint);
		bool flag = ((!bool_0) ? (num <= 0.5) : (num >= -0.5));
		using (IEnumerator<StairPlanPoint> enumerator = ilist_0.GetEnumerator())
		{
			StairPlanPoint current;
			double num2;
			bool flag2;
			for (; enumerator.MoveNext(); stairPlanPoint = current, num = num2, flag = flag2)
			{
				current = enumerator.Current;
				num2 = GgTc4tBPR6O(stairPlanPoint_0, stairPlanPoint_1, current);
				flag2 = ((!bool_0) ? (num2 <= 0.5) : (num2 >= -0.5));
				if (flag2 != flag)
				{
					double num3 = num - num2;
					if (Math.Abs(num3) > 1E-09)
					{
						double num4 = num / num3;
						list.Add(new StairPlanPoint(stairPlanPoint.X + num4 * (current.X - stairPlanPoint.X), stairPlanPoint.Y + num4 * (current.Y - stairPlanPoint.Y)));
						if (!flag2)
						{
							continue;
						}
						goto IL_00fe;
					}
				}
				if (!flag2)
				{
					continue;
				}
				goto IL_00fe;
				IL_00fe:
				list.Add(new StairPlanPoint(current.X, current.Y));
			}
		}
		return gnFc4p8B6G9(list);
	}

	private static List<StairPlanPoint> gnFc4p8B6G9(IEnumerable<StairPlanPoint> ienumerable_0)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		foreach (StairPlanPoint item in ienumerable_0 ?? Enumerable.Empty<StairPlanPoint>())
		{
			if (list.Count == 0 || Distance(list[list.Count - 1], item) > 0.5)
			{
				list.Add(new StairPlanPoint(item.X, item.Y));
			}
		}
		if (list.Count > 2 && Distance(list[0], list[list.Count - 1]) <= 0.5)
		{
			list.RemoveAt(list.Count - 1);
		}
		bool flag;
		do
		{
			flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.Count <= 3)
				{
					break;
				}
				StairPlanPoint stairPlanPoint = list[(i - 1 + list.Count) % list.Count];
				StairPlanPoint stairPlanPoint2 = list[i];
				StairPlanPoint stairPlanPoint3 = list[(i + 1) % list.Count];
				if (Math.Abs((stairPlanPoint2.X - stairPlanPoint.X) * (stairPlanPoint3.Y - stairPlanPoint2.Y) - (stairPlanPoint2.Y - stairPlanPoint.Y) * (stairPlanPoint3.X - stairPlanPoint2.X)) <= 0.5)
				{
					list.RemoveAt(i);
					flag = true;
					break;
				}
			}
		}
		while (flag);
		return list;
	}

	private static double GgTc4tBPR6O(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, StairPlanPoint stairPlanPoint_2)
	{
		return (stairPlanPoint_1.X - stairPlanPoint_0.X) * (stairPlanPoint_2.Y - stairPlanPoint_0.Y) - (stairPlanPoint_1.Y - stairPlanPoint_0.Y) * (stairPlanPoint_2.X - stairPlanPoint_0.X);
	}

	private static void PBrc4zmbJD1(StairImportedPlan stairImportedPlan_0)
	{
		if (stairImportedPlan_0?.Divisions == null || stairImportedPlan_0.Divisions.Count < 2)
		{
			return;
		}
		for (int i = 0; i < stairImportedPlan_0.IntervalCount; i++)
		{
			StairPlanDivision stairPlanDivision = stairImportedPlan_0.Divisions[i];
			StairPlanDivision stairPlanDivision2 = stairImportedPlan_0.Divisions[i + 1];
			double num = stairPlanDivision.End.X - stairPlanDivision.Start.X;
			double num2 = stairPlanDivision.End.Y - stairPlanDivision.Start.Y;
			double num3 = stairPlanDivision2.End.X - stairPlanDivision2.Start.X;
			double num4 = stairPlanDivision2.End.Y - stairPlanDivision2.Start.Y;
			double num5 = Math.Sqrt(num * num + num2 * num2);
			double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
			if (num5 >= 1.0 && !(num6 < 1.0) && Math.Abs((num * num4 - num2 * num3) / (num5 * num6)) > 0.17 && (V0bcoVFcMdb(stairImportedPlan_0, i - 1) || V0bcoVFcMdb(stairImportedPlan_0, i + 1)))
			{
				stairImportedPlan_0.WinderIntervalIndices.Add(i);
			}
		}
	}

	private static bool V0bcoVFcMdb(StairImportedPlan stairImportedPlan_0, int int_0)
	{
		if (stairImportedPlan_0?.Divisions == null || int_0 < 0 || int_0 >= stairImportedPlan_0.IntervalCount)
		{
			return false;
		}
		StairPlanDivision stairPlanDivision = stairImportedPlan_0.Divisions[int_0];
		StairPlanDivision stairPlanDivision2 = stairImportedPlan_0.Divisions[int_0 + 1];
		double num = stairPlanDivision.End.X - stairPlanDivision.Start.X;
		double num2 = stairPlanDivision.End.Y - stairPlanDivision.Start.Y;
		double num3 = stairPlanDivision2.End.X - stairPlanDivision2.Start.X;
		double num4 = stairPlanDivision2.End.Y - stairPlanDivision2.Start.Y;
		double num5 = Math.Sqrt(num * num + num2 * num2);
		double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (!(num5 >= 1.0) || num6 < 1.0)
		{
			return false;
		}
		return Math.Abs((num * num4 - num2 * num3) / (num5 * num6)) > 0.17;
	}

	private static int O2icon8w1Lk(StairRawProfile stairRawProfile_0, StairImportedPlan stairImportedPlan_0)
	{
		List<List<StairPlanPoint>> list = liCcoH7jDZn(stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) => segment.Kind == StairRawProfileKind.LandingBoundary).ToList());
		if (list.Count != 0)
		{
			while (stairImportedPlan_0.IntervalPolygons.Count < stairImportedPlan_0.IntervalCount)
			{
				stairImportedPlan_0.IntervalPolygons.Add(new StairPlanPolygon());
			}
			int num = 0;
			foreach (List<StairPlanPoint> item in list)
			{
				List<int> list2 = new List<int>();
				for (int num2 = 0; num2 < stairImportedPlan_0.IntervalCount; num2++)
				{
					StairPlanPoint midPoint = stairImportedPlan_0.Divisions[num2].MidPoint;
					StairPlanPoint midPoint2 = stairImportedPlan_0.Divisions[num2 + 1].MidPoint;
					if (StairPolygonHelper.FS1cFWQ37Kr(new StairPlanPoint((midPoint.X + midPoint2.X) / 2.0, (midPoint.Y + midPoint2.Y) / 2.0), item))
					{
						list2.Add(num2);
					}
				}
				foreach (List<int> item2 in e1rcosbccib(list2))
				{
					int num3 = item2[0];
					int num4 = item2[item2.Count - 1];
					List<StairPlanDivision> ilist_ = stairImportedPlan_0.Divisions.Skip(num3).Take(num4 - num3 + 2).ToList();
					if (!IV9c4FYWDbd(item, ilist_, out var list_) || list_.Count != item2.Count)
					{
						if (item2.Count != 1)
						{
							continue;
						}
						list_ = new List<StairPlanPolygon>
						{
							new StairPlanPolygon
							{
								Points = item.Select((StairPlanPoint point) => new StairPlanPoint(point.X, point.Y)).ToList()
							}
						};
					}
					for (int num5 = 0; num5 < item2.Count; num5++)
					{
						int num6 = item2[num5];
						stairImportedPlan_0.IntervalPolygons[num6] = list_[num5];
						if (item2.Count == 1)
						{
							stairImportedPlan_0.WinderIntervalIndices?.Remove(num6);
						}
						if (!stairImportedPlan_0.WinderIntervalIndices.Contains(num6) && !stairImportedPlan_0.LandingIntervalIndices.Contains(num6))
						{
							stairImportedPlan_0.LandingIntervalIndices.Add(num6);
						}
					}
					num++;
				}
			}
			stairImportedPlan_0.LandingIntervalIndices.Sort();
			return num;
		}
		return 0;
	}

	private static List<List<int>> e1rcosbccib(IList<int> ilist_0)
	{
		List<List<int>> list = new List<List<int>>();
		foreach (int item in ilist_0 ?? new List<int>())
		{
			if (list.Count == 0 || list[list.Count - 1].Last() + 1 != item)
			{
				list.Add(new List<int>());
			}
			list[list.Count - 1].Add(item);
		}
		return list;
	}

	private static List<List<StairPlanPoint>> liCcoH7jDZn(List<StairRawProfileSegment> list_0)
	{
		List<List<StairPlanPoint>> list = new List<List<StairPlanPoint>>();
		List<StairRawProfileSegment> list2 = new List<StairRawProfileSegment>(list_0);
		while (list2.Count >= 3)
		{
			StairRawProfileSegment stairRawProfileSegment = list2[0];
			list2.RemoveAt(0);
			List<StairPlanPoint> list3 = new List<StairPlanPoint> { stairRawProfileSegment.Start, stairRawProfileSegment.End };
			while (true)
			{
				StairPlanPoint first = list3[list3.Count - 1];
				if (list3.Count < 3 || !(Distance(first, list3[0]) <= 20.0))
				{
					StairRawProfileSegment stairRawProfileSegment2 = null;
					bool flag = true;
					double num = double.MaxValue;
					foreach (StairRawProfileSegment item in list2)
					{
						double num2 = Distance(first, item.Start);
						double num3 = Distance(first, item.End);
						if (!(num2 >= num))
						{
							num = num2;
							stairRawProfileSegment2 = item;
							flag = true;
						}
						if (num3 < num)
						{
							num = num3;
							stairRawProfileSegment2 = item;
							flag = false;
						}
					}
					if (stairRawProfileSegment2 == null || num > 20.0)
					{
						break;
					}
					list3.Add((!flag) ? stairRawProfileSegment2.Start : stairRawProfileSegment2.End);
					list2.Remove(stairRawProfileSegment2);
					continue;
				}
				list3.RemoveAt(list3.Count - 1);
				list.Add(list3);
				break;
			}
		}
		return list.Where((List<StairPlanPoint> loop) => loop.Count >= 3 && StairPolygonHelper.VWCcFImgxNB(loop)).ToList();
	}

	private static List<StairPlanPoint> aUucoUDd2Pm(StairRawProfile stairRawProfile_0, out string string_0)
	{
		List<StairPlanPoint> list = ElFcoLmBfr9(stairRawProfile_0, bool_0: false, out var string_1);
		if (list.Count < 3)
		{
			List<StairPlanPoint> list2 = ElFcoLmBfr9(stairRawProfile_0, bool_0: true, out var string_2);
			if (list2.Count < 3)
			{
				string_0 = string_1;
				return new List<StairPlanPoint>();
			}
			string_0 = string_2 + " (dung ca canh Chieu nghi lam duong bao)";
			return list2;
		}
		string_0 = string_1;
		return list;
	}

	private static List<StairPlanPoint> ElFcoLmBfr9(StairRawProfile stairRawProfile_0, bool bool_0, out string string_0)
	{
		string_0 = string.Empty;
		List<StairRawProfileSegment> list = stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) =>
		{
			if (segment.Kind == StairRawProfileKind.RunBoundary)
			{
				return true;
			}
			return bool_0 && segment.Kind == StairRawProfileKind.LandingBoundary;
		}).ToList();
		int count = list.Count;
		List<StairPlanPoint> list2 = new List<StairPlanPoint>();
		if (list.Count >= 3)
		{
			StairRawProfileSegment stairRawProfileSegment = list[0];
			list.RemoveAt(0);
			list2.Add(stairRawProfileSegment.Start);
			list2.Add(stairRawProfileSegment.End);
			while (list.Count > 0)
			{
				StairPlanPoint first = list2[list2.Count - 1];
				StairRawProfileSegment stairRawProfileSegment2 = null;
				bool flag = true;
				double num = double.MaxValue;
				foreach (StairRawProfileSegment item in list)
				{
					double num2 = Distance(first, item.Start);
					double num3 = Distance(first, item.End);
					if (!(num2 >= num))
					{
						num = num2;
						stairRawProfileSegment2 = item;
						flag = true;
					}
					if (num3 < num)
					{
						num = num3;
						stairRawProfileSegment2 = item;
						flag = false;
					}
				}
				if (stairRawProfileSegment2 == null || num > 200.0)
				{
					break;
				}
				list2.Add((!flag) ? stairRawProfileSegment2.Start : stairRawProfileSegment2.End);
				list.Remove(stairRawProfileSegment2);
			}
			while (list2.Count > 3 && Distance(list2[0], list2[list2.Count - 1]) < 1.0)
			{
				list2.RemoveAt(list2.Count - 1);
			}
			if (list.Count <= 0)
			{
				if (list2.Count >= 3)
				{
					double num4 = Distance(list2[0], list2[list2.Count - 1]);
					if (num4 <= 200.0)
					{
						if (StairPolygonHelper.VWCcFImgxNB(list2))
						{
							string_0 = $"Duong bao khep kin tu {count} duong Bien Run.";
							return list2;
						}
						string_0 = "Duong bao TU CAT - co the mot duong bi gan nham loai Bien Run. Kiem tra lai o che do Profile goc.";
						return new List<StairPlanPoint>();
					}
					string_0 = $"Duong bao HO {num4:F0}mm giua diem dau va diem cuoi. " + "Hay gan Bien Run cho canh con thieu de duong bao khep kin.";
					return new List<StairPlanPoint>();
				}
				string_0 = "Duong bao khong du ba dinh.";
				return new List<StairPlanPoint>();
			}
			string_0 = $"Duong bao chua khep kin: da noi duoc {count - list.Count}/{count} duong Bien Run, con {list.Count} duong roi khong noi vao " + "duoc (dau mut cach nhau qua 200mm). Hay gan Bien Run cho cac canh con thieu cua duong bao ngoai, ke ca canh o goc chieu nghi.";
			return new List<StairPlanPoint>();
		}
		string_0 = $"Chi co {count} duong Bien Run, khong du de khep kin duong bao.";
		return list2;
	}

	private static XYZ iqlcoCosKSm(IList<StairPlanDivision> ilist_0, int int_0, int int_1)
	{
		int num = int_0 + int_1;
		bool flag = false;
		if (num < 0 || num >= ilist_0.Count)
		{
			num = int_0 - int_1;
			flag = true;
		}
		if (num < 0 || num >= ilist_0.Count)
		{
			return null;
		}
		StairPlanPoint midPoint = ilist_0[int_0].MidPoint;
		StairPlanPoint midPoint2 = ilist_0[num].MidPoint;
		double num2 = ((int_1 >= 0) ? (midPoint2.X - midPoint.X) : (midPoint.X - midPoint2.X));
		double num3 = ((int_1 >= 0) ? (midPoint2.Y - midPoint.Y) : (midPoint.Y - midPoint2.Y));
		if (flag)
		{
			num2 = 0.0 - num2;
			num3 = 0.0 - num3;
		}
		double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
		if (num4 >= 1E-06)
		{
			return new XYZ(num2 / num4, num3 / num4, 0.0);
		}
		return null;
	}

	private static XYZ aNNcoiu46qJ(StairPlanPoint stairPlanPoint_0)
	{
		return new XYZ(UnitUtils.ConvertToInternalUnits(stairPlanPoint_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertToInternalUnits(stairPlanPoint_0.Y, UnitTypeId.Millimeters), 0.0);
	}

	private static StairPlanPoint c73coe5g9Lm(XYZ xyz_0)
	{
		return new StairPlanPoint(UnitUtils.ConvertFromInternalUnits(xyz_0.X, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Y, UnitTypeId.Millimeters));
	}

	private static List<StairPlanPoint> W7bcolfMmsK(StairRawProfile stairRawProfile_0)
	{
		List<StairRawProfileSegment> list = stairRawProfile_0.Segments.Where((StairRawProfileSegment segment) => segment.Kind == StairRawProfileKind.StairPath).ToList();
		List<StairPlanPoint> list2 = new List<StairPlanPoint>();
		if (list.Count != 0)
		{
			StairRawProfileSegment stairRawProfileSegment = list[0];
			list.RemoveAt(0);
			list2.Add(stairRawProfileSegment.Start);
			list2.Add(stairRawProfileSegment.End);
			while (list.Count > 0)
			{
				StairPlanPoint first = list2[0];
				StairPlanPoint first2 = list2[list2.Count - 1];
				StairRawProfileSegment stairRawProfileSegment2 = null;
				int num = 0;
				double num2 = double.MaxValue;
				foreach (StairRawProfileSegment item in list)
				{
					double num3 = Distance(first2, item.Start);
					double num4 = Distance(first2, item.End);
					double num5 = Distance(first, item.End);
					double num6 = Distance(first, item.Start);
					if (!(num3 >= num2))
					{
						num2 = num3;
						stairRawProfileSegment2 = item;
						num = 0;
					}
					if (!(num4 >= num2))
					{
						num2 = num4;
						stairRawProfileSegment2 = item;
						num = 1;
					}
					if (!(num5 >= num2))
					{
						num2 = num5;
						stairRawProfileSegment2 = item;
						num = 2;
					}
					if (num6 < num2)
					{
						num2 = num6;
						stairRawProfileSegment2 = item;
						num = 3;
					}
				}
				if (stairRawProfileSegment2 == null || num2 > 5000.0)
				{
					break;
				}
				switch (num)
				{
				default:
					list2.Insert(0, stairRawProfileSegment2.End);
					break;
				case 0:
					list2.Add(stairRawProfileSegment2.End);
					break;
				case 1:
					list2.Add(stairRawProfileSegment2.Start);
					break;
				case 2:
					list2.Insert(0, stairRawProfileSegment2.Start);
					break;
				}
				list.Remove(stairRawProfileSegment2);
			}
			return list2;
		}
		return list2;
	}

	private static List<StairRawProfileSegment> SNBcoMHlyah(List<StairRawProfileSegment> list_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_0)
	{
		if (list_0 == null || list_0.Count <= 1 || ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
		{
			return list_0 ?? new List<StairRawProfileSegment>();
		}
		List<StairRawProfileSegment> list = list_0.OrderBy((StairRawProfileSegment segment) => xB7cojrHwvq(ireadOnlyList_0, bp5coNAAlw0(segment))).ToList();
		int num = 0;
		while (num < list.Count - 1)
		{
			if (XnDco90VUR5(list[num], list[num + 1], 35.0, out var ziUhlqwXVgQ))
			{
				int num2;
				for (num2 = num + 1; num2 + 1 < list.Count && dYIcoxA649K(list[num2 + 1], ziUhlqwXVgQ, 35.0); num2++)
				{
				}
				StairPlanPoint stairPlanPoint = ((num <= 0) ? ireadOnlyList_0[0] : bp5coNAAlw0(list[num - 1]));
				StairPlanPoint stairPlanPoint2 = ((num <= 0) ? ireadOnlyList_0[1] : bp5coNAAlw0(list[num]));
				StairPlanPoint stairPlanPoint3 = ((num2 + 1 >= list.Count) ? ireadOnlyList_0[ireadOnlyList_0.Count - 2] : bp5coNAAlw0(list[num2]));
				StairPlanPoint stairPlanPoint4 = ((num2 + 1 >= list.Count) ? ireadOnlyList_0[ireadOnlyList_0.Count - 1] : bp5coNAAlw0(list[num2 + 1]));
				double num3 = stairPlanPoint2.X - stairPlanPoint.X;
				double num4 = stairPlanPoint2.Y - stairPlanPoint.Y;
				double num5 = stairPlanPoint4.X - stairPlanPoint3.X;
				double num6 = stairPlanPoint4.Y - stairPlanPoint3.Y;
				StairPlanPoint stairPlanPoint5 = dTfcom7TJZE(list[num], ziUhlqwXVgQ);
				double num7 = stairPlanPoint5.X - ziUhlqwXVgQ.X;
				double num8 = stairPlanPoint5.Y - ziUhlqwXVgQ.Y;
				if (!(num3 * num3 + num4 * num4 <= 0.0001) && num5 * num5 + num6 * num6 > 0.0001 && num7 * num7 + num8 * num8 > 0.0001)
				{
					double num9 = num3 * num6 - num4 * num5;
					double hQThlg3GbPl = Math.Atan2(num8, num7);
					double FQahlaZm1vC = ((num9 < 0.0) ? (-1.0) : 1.0);
					List<StairRawProfileSegment> list2 = list.GetRange(num, num2 - num + 1).OrderBy((StairRawProfileSegment seg) =>
					{
						StairPlanPoint stairPlanPoint6 = dTfcom7TJZE(seg, ziUhlqwXVgQ);
						double num11;
						for (num11 = (Math.Atan2(stairPlanPoint6.Y - ziUhlqwXVgQ.Y, stairPlanPoint6.X - ziUhlqwXVgQ.X) - hQThlg3GbPl) * FQahlaZm1vC; num11 < -0.0001; num11 += Math.PI * 2.0)
						{
						}
						while (num11 >= 6.2830853071795865)
						{
							num11 -= Math.PI * 2.0;
						}
						return num11;
					}).ToList();
					for (int num10 = 0; num10 < list2.Count; num10++)
					{
						list[num + num10] = list2[num10];
					}
				}
				num = num2 + 1;
			}
			else
			{
				num++;
			}
		}
		return list;
	}

	private static bool XnDco90VUR5(StairRawProfileSegment stairRawProfileSegment_0, StairRawProfileSegment stairRawProfileSegment_1, double double_0, out StairPlanPoint stairPlanPoint_0)
	{
		stairPlanPoint_0 = null;
		StairPlanPoint[] array = new StairPlanPoint[2] { stairRawProfileSegment_0.Start, stairRawProfileSegment_0.End };
		foreach (StairPlanPoint stairPlanPoint in array)
		{
			StairPlanPoint[] array2 = new StairPlanPoint[2] { stairRawProfileSegment_1.Start, stairRawProfileSegment_1.End };
			foreach (StairPlanPoint stairPlanPoint2 in array2)
			{
				if (!(Distance(stairPlanPoint, stairPlanPoint2) > double_0))
				{
					stairPlanPoint_0 = new StairPlanPoint((stairPlanPoint.X + stairPlanPoint2.X) / 2.0, (stairPlanPoint.Y + stairPlanPoint2.Y) / 2.0);
					return true;
				}
			}
		}
		return false;
	}

	private static bool dYIcoxA649K(StairRawProfileSegment stairRawProfileSegment_0, StairPlanPoint stairPlanPoint_0, double double_0)
	{
		if (!(Distance(stairRawProfileSegment_0.Start, stairPlanPoint_0) > double_0))
		{
			return true;
		}
		return Distance(stairRawProfileSegment_0.End, stairPlanPoint_0) <= double_0;
	}

	private static StairPlanPoint dTfcom7TJZE(StairRawProfileSegment stairRawProfileSegment_0, StairPlanPoint stairPlanPoint_0)
	{
		if (!(Distance(stairRawProfileSegment_0.Start, stairPlanPoint_0) < Distance(stairRawProfileSegment_0.End, stairPlanPoint_0)))
		{
			return stairRawProfileSegment_0.Start;
		}
		return stairRawProfileSegment_0.End;
	}

	private static double xB7cojrHwvq(IReadOnlyList<StairPlanPoint> ireadOnlyList_0, StairPlanPoint stairPlanPoint_0)
	{
		double num = 0.0;
		double result = 0.0;
		double num2 = double.MaxValue;
		for (int i = 0; i + 1 < ireadOnlyList_0.Count; i++)
		{
			StairPlanPoint stairPlanPoint = ireadOnlyList_0[i];
			StairPlanPoint stairPlanPoint2 = ireadOnlyList_0[i + 1];
			double num3 = stairPlanPoint2.X - stairPlanPoint.X;
			double num4 = stairPlanPoint2.Y - stairPlanPoint.Y;
			double num5 = num3 * num3 + num4 * num4;
			double num6 = Math.Sqrt(num5);
			double num7 = ((num5 >= 1E-06) ? (((stairPlanPoint_0.X - stairPlanPoint.X) * num3 + (stairPlanPoint_0.Y - stairPlanPoint.Y) * num4) / num5) : 0.0);
			double num8 = Math.Max(0.0, Math.Min(1.0, num7));
			double num9 = Distance(new StairPlanPoint(stairPlanPoint.X + num3 * num8, stairPlanPoint.Y + num4 * num8), stairPlanPoint_0);
			if (!(num9 >= num2))
			{
				num2 = num9;
				double num10 = num8;
				if (i != 0 || !(num7 < 0.0))
				{
					if (i == ireadOnlyList_0.Count - 2 && num7 > 1.0)
					{
						num10 = num7;
					}
				}
				else
				{
					num10 = num7;
				}
				result = num + num10 * num6;
			}
			num += num6;
		}
		return result;
	}

	private static StairPlanPoint bp5coNAAlw0(StairRawProfileSegment stairRawProfileSegment_0)
	{
		return new StairPlanPoint((stairRawProfileSegment_0.Start.X + stairRawProfileSegment_0.End.X) / 2.0, (stairRawProfileSegment_0.Start.Y + stairRawProfileSegment_0.End.Y) / 2.0);
	}

	private static StairRawProfile MuYcocuGs23(IList<Ojv7g3hl0Xwb40rdjViS> ilist_0, XYZ xyz_0)
	{
		StairRawProfile stairRawProfile = new StairRawProfile
		{
			SourceOriginXInternal = xyz_0.X,
			SourceOriginYInternal = xyz_0.Y,
			SourceOriginZInternal = xyz_0.Z
		};
		foreach (Ojv7g3hl0Xwb40rdjViS item in ilist_0)
		{
			stairRawProfile.Segments.Add(new StairRawProfileSegment
			{
				SourceUniqueId = item.UniqueId,
				OriginalKind = StairRawProfileKind.Riser,
				Kind = StairRawProfileKind.Riser,
				Start = oqZcoTkP7Io(item.Start, xyz_0),
				End = oqZcoTkP7Io(item.End, xyz_0)
			});
		}
		return stairRawProfile;
	}

	private static StairPlanPoint oqZcoTkP7Io(XYZ xyz_0, XYZ xyz_1)
	{
		return new StairPlanPoint(UnitUtils.ConvertFromInternalUnits(xyz_0.X - xyz_1.X, UnitTypeId.Millimeters), UnitUtils.ConvertFromInternalUnits(xyz_0.Y - xyz_1.Y, UnitTypeId.Millimeters));
	}

	private static void DOdco3F8yoW(StairPlanDivision stairPlanDivision_0)
	{
		StairPlanPoint start = stairPlanDivision_0.Start;
		stairPlanDivision_0.Start = stairPlanDivision_0.End;
		stairPlanDivision_0.End = start;
	}

	private static double Distance(StairPlanPoint first, StairPlanPoint second)
	{
		return Math.Sqrt(Math.Pow(second.X - first.X, 2.0) + Math.Pow(second.Y - first.Y, 2.0));
	}

	private static double MQXcoZSwB82(double double_0)
	{
		return UnitUtils.ConvertFromInternalUnits(double_0, UnitTypeId.Millimeters);
	}

	internal static bool oeQvutrULvOK8dhb729d()
	{
		return BA9cpgrUUXRpCZP88kYQ == null;
	}
}
