using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class StairImportedPlan
{
	public enum StairIntervalRole
	{
		Auto,
		Step,
		Landing,
		Winder,
		Curved
	}

	public sealed class StairIntervalRoleOverride
	{
		private static object mdjOsNyQ7MxrWGjAaLZH;

		public int IntervalIndex { get; set; }

		public StairIntervalRole Role { get; set; }

		internal static bool gPMoT2yQOD3vMXN5rK2k()
		{
			return mdjOsNyQ7MxrWGjAaLZH == null;
		}
	}

	private static object kbbKhgrCtpuojuXKnAAV;

	public StairImportedPlanSource SourceKind { get; set; }

	public string SourceDocumentTitle { get; set; } = string.Empty;

	public string SourceLinkInstanceUniqueId { get; set; } = string.Empty;

	public string SourceLinkDocumentTitle { get; set; } = string.Empty;

	public string SourceViewUniqueId { get; set; } = string.Empty;

	public string SourceStairUniqueId { get; set; } = string.Empty;

	public string SourceStairName { get; set; } = string.Empty;

	public double SourceFloorToFloorMm { get; set; }

	public double SourceActualRiserMm { get; set; }

	public double SourceActualTreadMm { get; set; }

	public int SourceActualRiserCount { get; set; }

	public bool SourceEndsWithRiser { get; set; }

	public double SourceStairWidthMm { get; set; }

	public int SourceFlightCount { get; set; }

	public double SourceTreadFinishMm { get; set; }

	public double SourceRiserFinishMm { get; set; }

	public double SourceNosingLengthMm { get; set; }

	public double SourceStructuralDepthMm { get; set; }

	public string SourceRunTypeName { get; set; } = string.Empty;

	public string SourceTreadMaterialName { get; set; } = string.Empty;

	public string SourceRiserMaterialName { get; set; } = string.Empty;

	public int FootprintLandingCount { get; set; }

	public int TransitionIntervalCount { get; set; }

	public double SourceOriginXInternal { get; set; }

	public double SourceOriginYInternal { get; set; }

	public double SourceOriginZInternal { get; set; }

	public string SourceBaseLevelUniqueId { get; set; } = string.Empty;

	public double SourceBaseLevelElevationInternal { get; set; }

	public double SourceBaseOffsetInternal { get; set; }

	public List<StairPlanDivision> Divisions { get; set; } = new List<StairPlanDivision>();

	public List<int> LandingIntervalIndices { get; set; } = new List<int>();

	public List<int> WinderIntervalIndices { get; set; } = new List<int>();

	public List<int> CurvedIntervalIndices { get; set; } = new List<int>();

	public int RejectedCurvedIntervalCount { get; set; }

	public List<StairPlanPolygon> IntervalPolygons { get; set; } = new List<StairPlanPolygon>();

	public StairRawProfile RawProfile { get; set; }

	public bool UsesRawProfileRecognition { get; set; }

	public int IntervalCount
	{
		get
		{
			if (Divisions == null)
			{
				return 0;
			}
			return Math.Max(0, Divisions.Count - 1);
		}
	}

	public bool HasExplicitElevations
	{
		get
		{
			if (Divisions == null || Divisions.Count < 2)
			{
				return false;
			}
			return Divisions.All((StairPlanDivision division) => division.ElevationMm.HasValue);
		}
	}

	public int RiserCount
	{
		get
		{
			if (SourceActualRiserCount <= 0)
			{
				if (!HasExplicitElevations)
				{
					return IntervalCount;
				}
				return Enumerable.Range(0, IntervalCount).Count(IntervalHasRise);
			}
			return SourceActualRiserCount;
		}
	}

	public int TreadCount
	{
		get
		{
			if (!HasExplicitElevations)
			{
				return IntervalCount;
			}
			return Enumerable.Range(0, IntervalCount).Count(IntervalHasRise);
		}
	}

	public bool IsValid
	{
		get
		{
			if (Divisions != null)
			{
				return Divisions.Count >= 2;
			}
			return false;
		}
	}

	public List<StairIntervalRoleOverride> IntervalRoleOverrides { get; set; } = new List<StairIntervalRoleOverride>();

	public StairIntervalRole GetIntervalRole(int index)
	{
		List<StairIntervalRoleOverride> intervalRoleOverrides = IntervalRoleOverrides;
		object obj;
		if (intervalRoleOverrides != null)
		{
			obj = intervalRoleOverrides.FirstOrDefault((StairIntervalRoleOverride item) => item != null && item.IntervalIndex == index);
			if (obj != null)
			{
				return ((StairIntervalRoleOverride)obj).Role;
			}
		}
		else
		{
			obj = null;
		}
		return StairIntervalRole.Auto;
	}

	public void SetIntervalRole(int index, StairIntervalRole role)
	{
		if (index >= 0 && index < IntervalCount)
		{
			if (IntervalRoleOverrides == null)
			{
				IntervalRoleOverrides = new List<StairIntervalRoleOverride>();
			}
			IntervalRoleOverrides.RemoveAll((StairIntervalRoleOverride item) => item == null || item.IntervalIndex == index);
			if (role != StairIntervalRole.Auto)
			{
				IntervalRoleOverrides.Add(new StairIntervalRoleOverride
				{
					IntervalIndex = index,
					Role = role
				});
			}
		}
	}

	public void ClearIntervalRoles()
	{
		IntervalRoleOverrides?.Clear();
	}

	public void ReverseDirection()
	{
		if (Divisions == null || Divisions.Count < 2)
		{
			return;
		}
		int count = Divisions.Count;
		int intervalCount = count - 1;
		double? num = null;
		if (HasExplicitElevations)
		{
			double num2 = Divisions.Min((StairPlanDivision d) => d.ElevationMm.GetValueOrDefault());
			double num3 = Divisions.Max((StairPlanDivision d) => d.ElevationMm.GetValueOrDefault());
			num = num3 - num2;
		}
		Divisions.Reverse();
		if (num.HasValue && !(num.Value <= 0.0))
		{
			int num4 = 0;
			for (int num5 = 0; num5 < intervalCount; num5++)
			{
				int index = intervalCount - 1 - num5;
				if (IntervalHasRise(index))
				{
					num4++;
				}
			}
			if (num4 > 0)
			{
				double num6 = 0.0;
				double num7 = num.Value / (double)num4;
				Divisions[0].ElevationMm = 0.0;
				for (int num8 = 0; num8 < intervalCount; num8++)
				{
					int index2 = intervalCount - 1 - num8;
					if (IntervalHasRise(index2))
					{
						num6 += num7;
					}
					Divisions[num8 + 1].ElevationMm = num6;
				}
			}
		}
		if (IntervalPolygons != null && IntervalPolygons.Count > 0)
		{
			while (IntervalPolygons.Count < intervalCount)
			{
				IntervalPolygons.Add(new StairPlanPolygon());
			}
			while (IntervalPolygons.Count > intervalCount)
			{
				IntervalPolygons.RemoveAt(IntervalPolygons.Count - 1);
			}
			IntervalPolygons.Reverse();
		}
		List<int> landingIntervalIndices = LandingIntervalIndices;
		object obj;
		if (landingIntervalIndices != null)
		{
			obj = (from i in landingIntervalIndices
				select intervalCount - 1 - i into i
				where i >= 0 && i < intervalCount
				orderby i
				select i).ToList();
			if (obj != null)
			{
				goto IL_0142;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<int>();
		goto IL_0142;
		IL_01c2:
		object obj2;
		CurvedIntervalIndices = (List<int>)obj2;
		if (IntervalRoleOverrides == null)
		{
			return;
		}
		foreach (StairIntervalRoleOverride intervalRoleOverride in IntervalRoleOverrides)
		{
			if (intervalRoleOverride != null)
			{
				intervalRoleOverride.IntervalIndex = intervalCount - 1 - intervalRoleOverride.IntervalIndex;
			}
		}
		return;
		IL_0142:
		LandingIntervalIndices = (List<int>)obj;
		List<int> winderIntervalIndices = WinderIntervalIndices;
		object obj3;
		if (winderIntervalIndices != null)
		{
			obj3 = (from i in winderIntervalIndices
				select intervalCount - 1 - i into i
				where i >= 0 && i < intervalCount
				orderby i
				select i).ToList();
			if (obj3 != null)
			{
				goto IL_01a8;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = new List<int>();
		goto IL_01a8;
		IL_01a8:
		WinderIntervalIndices = (List<int>)obj3;
		List<int> curvedIntervalIndices = CurvedIntervalIndices;
		if (curvedIntervalIndices == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = (from i in curvedIntervalIndices
				select intervalCount - 1 - i into i
				where i >= 0 && i < intervalCount
				orderby i
				select i).ToList();
			if (obj2 != null)
			{
				goto IL_01c2;
			}
		}
		obj2 = new List<int>();
		goto IL_01c2;
	}

	public bool IsLandingInterval(int index)
	{
		StairIntervalRole intervalRole = GetIntervalRole(index);
		if (intervalRole != StairIntervalRole.Auto)
		{
			return intervalRole == StairIntervalRole.Landing;
		}
		if (LandingIntervalIndices == null)
		{
			return false;
		}
		return LandingIntervalIndices.Contains(index);
	}

	public bool IsWinderInterval(int index)
	{
		StairIntervalRole intervalRole = GetIntervalRole(index);
		if (intervalRole != StairIntervalRole.Auto)
		{
			return intervalRole == StairIntervalRole.Winder;
		}
		if (WinderIntervalIndices == null)
		{
			return false;
		}
		return WinderIntervalIndices.Contains(index);
	}

	public bool SplitIntervalByDiagonal(int index, out string message)
	{
		message = string.Empty;
		if (index < 0 || index >= IntervalCount)
		{
			message = "Khong co khoang nao dang duoc chon.";
			return false;
		}
		IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
		if (intervalPolygon.Count < 4)
		{
			message = "Chi tach duoc o co bon dinh tro len (o quay dau).";
			return false;
		}
		StairPlanDivision stairPlanDivision = Divisions[index];
		StairPlanDivision stairPlanDivision2 = Divisions[index + 1];
		StairPlanPoint inner = null;
		double num = double.MaxValue;
		StairPlanPoint[] array = new StairPlanPoint[2] { stairPlanDivision.Start, stairPlanDivision.End };
		foreach (StairPlanPoint stairPlanPoint in array)
		{
			StairPlanPoint[] array2 = new StairPlanPoint[2] { stairPlanDivision2.Start, stairPlanDivision2.End };
			foreach (StairPlanPoint stairPlanPoint2 in array2)
			{
				double num2 = Distance(stairPlanPoint, stairPlanPoint2);
				if (num2 < num)
				{
					num = num2;
					inner = new StairPlanPoint((stairPlanPoint.X + stairPlanPoint2.X) / 2.0, (stairPlanPoint.Y + stairPlanPoint2.Y) / 2.0);
				}
			}
		}
		if (inner != null)
		{
			StairPlanPoint stairPlanPoint3 = intervalPolygon.OrderByDescending((StairPlanPoint point) => Distance(point, inner)).First();
			if (Distance(inner, stairPlanPoint3) >= 1.0)
			{
				double num3 = stairPlanPoint3.X - inner.X;
				double num4 = stairPlanPoint3.Y - inner.Y;
				double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
				double num6 = (0.0 - num4) / num5;
				double num7 = num3 / num5;
				List<StairPlanPoint> list = ClipByHalfPlane(intervalPolygon, inner, num6, num7);
				List<StairPlanPoint> list2 = ClipByHalfPlane(intervalPolygon, inner, 0.0 - num6, 0.0 - num7);
				if (list.Count < 3 || list2.Count < 3)
				{
					message = "Duong cheo khong cat o thanh hai phan hop le.";
					return false;
				}
				if (!HalfContainsDivision(list, stairPlanDivision))
				{
					List<StairPlanPoint> list3 = list;
					list = list2;
					list2 = list3;
				}
				StairPlanDivision item = new StairPlanDivision
				{
					Start = new StairPlanPoint(inner.X, inner.Y),
					End = new StairPlanPoint(stairPlanPoint3.X, stairPlanPoint3.Y),
					SourceUniqueId = stairPlanDivision2.SourceUniqueId,
					ElevationMm = stairPlanDivision2.ElevationMm
				};
				Divisions.Insert(index + 1, item);
				while (IntervalPolygons.Count < IntervalCount)
				{
					IntervalPolygons.Add(new StairPlanPolygon());
				}
				IntervalPolygons.Insert(index + 1, new StairPlanPolygon());
				IntervalPolygons[index] = new StairPlanPolygon
				{
					Points = list
				};
				IntervalPolygons[index + 1] = new StairPlanPolygon
				{
					Points = list2
				};
				while (IntervalPolygons.Count > IntervalCount)
				{
					IntervalPolygons.RemoveAt(IntervalPolygons.Count - 1);
				}
				ShiftIndicesAfterSplit(LandingIntervalIndices, index);
				ShiftIndicesAfterSplit(WinderIntervalIndices, index);
				ShiftIndicesAfterSplit(CurvedIntervalIndices, index);
				foreach (StairIntervalRoleOverride item2 in IntervalRoleOverrides ?? new List<StairIntervalRoleOverride>())
				{
					if (item2 != null && item2.IntervalIndex > index)
					{
						item2.IntervalIndex++;
					}
				}
				message = $"Da tach o thanh khoang {index + 1} va {index + 2}. " + "Co bac nam o nua dau; hay gan vai tro cho tung nua.";
				return true;
			}
			message = "O qua nho de tach.";
			return false;
		}
		message = "Khong xac dinh duoc goc trong cua o.";
		return false;
	}

	private static void ShiftIndicesAfterSplit(List<int> indices, int splitIndex)
	{
		if (indices == null)
		{
			return;
		}
		for (int i = 0; i < indices.Count; i++)
		{
			if (indices[i] > splitIndex)
			{
				indices[i]++;
			}
		}
	}

	private static bool HalfContainsDivision(IReadOnlyList<StairPlanPoint> half, StairPlanDivision division)
	{
		StairPlanPoint middle = new StairPlanPoint((division.Start.X + division.End.X) / 2.0, (division.Start.Y + division.End.Y) / 2.0);
		return half.Any((StairPlanPoint point) => !(Distance(point, division.Start) >= 1.0) || Distance(point, division.End) < 1.0 || Distance(point, middle) < 1.0);
	}

	public double GetWinderGroupBaseTopMm(int index, double fallbackRiserMm)
	{
		if (!IsWinderInterval(index))
		{
			return GetDivisionElevationMm(index + 1, fallbackRiserMm);
		}
		int num = index;
		while (num - 1 >= 0 && IsWinderInterval(num - 1))
		{
			num--;
		}
		return GetDivisionElevationMm(num + 1, fallbackRiserMm);
	}

	public bool IsCurvedInterval(int index)
	{
		StairIntervalRole intervalRole = GetIntervalRole(index);
		if (intervalRole != StairIntervalRole.Auto)
		{
			return intervalRole == StairIntervalRole.Curved;
		}
		return HasArcGeometry(index);
	}

	public bool HasArcGeometry(int index)
	{
		if (CurvedIntervalIndices == null)
		{
			return false;
		}
		return CurvedIntervalIndices.Contains(index);
	}

	public bool IsFlatInterval(int index)
	{
		if (IsLandingInterval(index))
		{
			return true;
		}
		return IsWinderInterval(index);
	}

	public double GetFlatIntervalStructureTopMm(int index, double fallbackRiserMm)
	{
		if (IsWinderInterval(index))
		{
			return GetWinderGroupBaseTopMm(index, fallbackRiserMm);
		}
		return GetDivisionElevationMm(index + 1, fallbackRiserMm);
	}

	public IReadOnlyList<StairPlanPoint> GetIntervalPolygon(int index)
	{
		if (index < 0 || index >= IntervalCount)
		{
			return Array.Empty<StairPlanPoint>();
		}
		if (IntervalPolygons == null || index >= IntervalPolygons.Count || IntervalPolygons[index] == null || !IntervalPolygons[index].IsValid)
		{
			StairPlanDivision stairPlanDivision = Divisions[index];
			StairPlanDivision stairPlanDivision2 = Divisions[index + 1];
			bool flag = SegmentsIntersect(stairPlanDivision.End, stairPlanDivision2.End, stairPlanDivision2.Start, stairPlanDivision.Start);
			List<StairPlanPoint> list = new List<StairPlanPoint>
			{
				new StairPlanPoint(stairPlanDivision.Start.X, stairPlanDivision.Start.Y),
				new StairPlanPoint(stairPlanDivision.End.X, stairPlanDivision.End.Y),
				(!flag) ? new StairPlanPoint(stairPlanDivision2.End.X, stairPlanDivision2.End.Y) : new StairPlanPoint(stairPlanDivision2.Start.X, stairPlanDivision2.Start.Y),
				(!flag) ? new StairPlanPoint(stairPlanDivision2.Start.X, stairPlanDivision2.Start.Y) : new StairPlanPoint(stairPlanDivision2.End.X, stairPlanDivision2.End.Y)
			};
			for (int num = list.Count - 1; num >= 0; num--)
			{
				StairPlanPoint first = list[num];
				StairPlanPoint second = list[(num + list.Count - 1) % list.Count];
				if (!(Distance(first, second) > 0.5))
				{
					list.RemoveAt(num);
				}
			}
			if (SignedArea(list) < 0.0)
			{
				list.Reverse();
			}
			return list;
		}
		List<StairPlanPoint> list2 = IntervalPolygons[index].Points.Select((StairPlanPoint point) => new StairPlanPoint(point.X, point.Y)).ToList();
		if (!(SignedArea(list2) >= 0.0))
		{
			list2.Reverse();
		}
		return list2;
	}

	public double GetIntervalRunMm(int index)
	{
		if (index < 0 || index >= IntervalCount)
		{
			return 0.0;
		}
		return Distance(Divisions[index].MidPoint, Divisions[index + 1].MidPoint);
	}

	public bool IntervalHasRise(int index)
	{
		if (index < 0 || index >= IntervalCount)
		{
			return false;
		}
		if (HasExplicitElevations)
		{
			return Divisions[index + 1].ElevationMm.GetValueOrDefault() - Divisions[index].ElevationMm.GetValueOrDefault() > 0.5;
		}
		return true;
	}

	public double GetDivisionElevationMm(int index, double fallbackRiserMm)
	{
		if (index < 0 || index >= Divisions.Count)
		{
			return 0.0;
		}
		return Divisions[index].ElevationMm ?? ((double)index * fallbackRiserMm);
	}

	public StairLandingSlab BuildLandingTransition(int landingIntervalIndex, double waistMm, double mortarMm, double treadFinishMm, double fallbackRiserMm)
	{
		int num = landingIntervalIndex - 1;
		if (!IsFlatInterval(landingIntervalIndex) || num < 0 || IsFlatInterval(num))
		{
			return null;
		}
		double intervalRunMm = GetIntervalRunMm(num);
		double intervalRunMm2 = GetIntervalRunMm(landingIntervalIndex);
		if (!(intervalRunMm > 1.0) || intervalRunMm2 <= 1.0 || !(waistMm > 1.0))
		{
			return null;
		}
		StairPlanDivision stairPlanDivision = Divisions[num];
		StairPlanDivision stairPlanDivision2 = Divisions[landingIntervalIndex];
		StairPlanPoint midPoint = stairPlanDivision.MidPoint;
		StairPlanPoint midPoint2 = stairPlanDivision2.MidPoint;
		double num2 = (midPoint2.X - midPoint.X) / intervalRunMm;
		double num3 = (midPoint2.Y - midPoint.Y) / intervalRunMm;
		double num4 = GetDivisionElevationMm(num, fallbackRiserMm) - treadFinishMm;
		double num5 = GetDivisionElevationMm(landingIntervalIndex, fallbackRiserMm) - treadFinishMm;
		double num6 = GetFlatIntervalStructureTopMm(landingIntervalIndex, fallbackRiserMm) - treadFinishMm;
		double num7 = (num5 - num4) / intervalRunMm;
		if (num7 > 1E-06)
		{
			double intervalSlopeFactor = GetIntervalSlopeFactor(num, fallbackRiserMm);
			double num8 = num5 - (mortarMm + waistMm) * intervalSlopeFactor;
			double num9 = num6 - mortarMm - waistMm;
			double num10 = Math.Min(Math.Max(1.0, (num9 - num8) / num7), intervalRunMm2 * 0.95);
			List<StairPlanPoint> list = new List<StairPlanPoint>
			{
				new StairPlanPoint(stairPlanDivision2.Start.X, stairPlanDivision2.Start.Y),
				new StairPlanPoint(stairPlanDivision2.End.X, stairPlanDivision2.End.Y),
				new StairPlanPoint(stairPlanDivision2.End.X + num2 * num10, stairPlanDivision2.End.Y + num3 * num10),
				new StairPlanPoint(stairPlanDivision2.Start.X + num2 * num10, stairPlanDivision2.Start.Y + num3 * num10)
			};
			List<double> list2 = new List<double> { num8, num8, num9, num9 };
			List<double> list3 = Enumerable.Repeat(num6 - mortarMm, 4).ToList();
			if (SignedArea(list) < 0.0)
			{
				list.Reverse();
				list2.Reverse();
				list3.Reverse();
			}
			return new StairLandingSlab
			{
				LandingIntervalIndex = landingIntervalIndex,
				LowerIntervalIndex = num,
				DepthMm = num10,
				Polygon = list,
				BottomElevationsMm = list2,
				TopElevationsMm = list3
			};
		}
		return null;
	}

	public double GetIntervalSlopeFactor(int index, double fallbackRiserMm)
	{
		double intervalSlope = GetIntervalSlope(index, fallbackRiserMm);
		return Math.Sqrt(1.0 + intervalSlope * intervalSlope);
	}

	public double GetIntervalSlope(int index, double fallbackRiserMm)
	{
		if (index < 0 || index >= IntervalCount || IsLandingInterval(index))
		{
			return 0.0;
		}
		double intervalRunMm = GetIntervalRunMm(index);
		if (intervalRunMm > 1.0)
		{
			return Math.Abs(GetDivisionElevationMm(index + 1, fallbackRiserMm) - GetDivisionElevationMm(index, fallbackRiserMm)) / intervalRunMm;
		}
		return 0.0;
	}

	public double GetFlightStartTrimMm(int index, double waistMm, double mortarMm, double fallbackRiserMm)
	{
		if (index <= 0 || index >= IntervalCount)
		{
			return 0.0;
		}
		if (IsLandingInterval(index) || !IsLandingInterval(index - 1))
		{
			return 0.0;
		}
		double intervalSlope = GetIntervalSlope(index, fallbackRiserMm);
		if (!(intervalSlope <= 1E-06))
		{
			double num = Math.Sqrt(1.0 + intervalSlope * intervalSlope);
			return Math.Min((mortarMm + waistMm) * (num - 1.0) / intervalSlope, GetIntervalRunMm(index) * 0.45);
		}
		return 0.0;
	}

	public IReadOnlyList<StairPlanPoint> BuildRiserFaceStrip(int index, double depthMm)
	{
		if (index < 0 || index >= IntervalCount || !(depthMm > 0.01))
		{
			return new List<StairPlanPoint>();
		}
		if (TryGetRiserFaceFrame(index, out var _, out var normalX, out var normalY))
		{
			StairPlanDivision stairPlanDivision = Divisions[index];
			List<StairPlanPoint> list = new List<StairPlanPoint>
			{
				new StairPlanPoint(stairPlanDivision.Start.X, stairPlanDivision.Start.Y),
				new StairPlanPoint(stairPlanDivision.End.X, stairPlanDivision.End.Y),
				new StairPlanPoint(stairPlanDivision.End.X + normalX * depthMm, stairPlanDivision.End.Y + normalY * depthMm),
				new StairPlanPoint(stairPlanDivision.Start.X + normalX * depthMm, stairPlanDivision.Start.Y + normalY * depthMm)
			};
			if (!(SignedArea(list) >= 0.0))
			{
				list.Reverse();
			}
			return list;
		}
		return new List<StairPlanPoint>();
	}

	public List<StairImportedEdge> GetBeamCandidateEdges(double mortarMm, double treadFinishMm, double fallbackRiserMm)
	{
		List<StairImportedEdge> list = new List<StairImportedEdge>();
		for (int index = 0; index < IntervalCount; index++)
		{
			if (IsCurvedInterval(index))
			{
				continue;
			}
			IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
			if (intervalPolygon.Count < 3)
			{
				continue;
			}
			bool flat = IsLandingInterval(index) || IsWinderInterval(index);
			double intervalSlopeFactor = GetIntervalSlopeFactor(index, fallbackRiserMm);
			double mortarVertMm = mortarMm * intervalSlopeFactor;
			double startElevation = GetDivisionElevationMm(index, fallbackRiserMm);
			double endElevation = GetDivisionElevationMm(index + 1, fallbackRiserMm);
			double runMm = Math.Max(1.0, GetIntervalRunMm(index));
			double flatTopMm = ((!IsWinderInterval(index)) ? endElevation : GetWinderGroupBaseTopMm(index, fallbackRiserMm)) - treadFinishMm - mortarMm;
			Func<StairPlanPoint, double> func = (StairPlanPoint point) =>
			{
				if (!flat)
				{
					double num5 = Math.Max(0.0, Math.Min(1.0, GetDistanceFromRiserFaceMm(index, point) / runMm));
					return startElevation + (endElevation - startElevation) * num5 - treadFinishMm - mortarVertMm;
				}
				return flatTopMm;
			};
			double structureTopMm = ((!flat) ? (endElevation - treadFinishMm - mortarVertMm) : flatTopMm);
			for (int num = 0; num < intervalPolygon.Count; num++)
			{
				StairPlanPoint stairPlanPoint = intervalPolygon[num];
				StairPlanPoint stairPlanPoint2 = intervalPolygon[(num + 1) % intervalPolygon.Count];
				double num2 = stairPlanPoint2.X - stairPlanPoint.X;
				double num3 = stairPlanPoint2.Y - stairPlanPoint.Y;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (num4 >= 1.0)
				{
					list.Add(new StairImportedEdge
					{
						Start = new StairPlanPoint(stairPlanPoint.X, stairPlanPoint.Y),
						End = new StairPlanPoint(stairPlanPoint2.X, stairPlanPoint2.Y),
						StructureTopMm = structureTopMm,
						StartTopMm = func(stairPlanPoint),
						EndTopMm = func(stairPlanPoint2),
						OutwardX = num3 / num4,
						OutwardY = (0.0 - num2) / num4
					});
				}
			}
		}
		return FinishBeamCandidateEdges(list);
	}

	public static List<StairImportedEdge> FinishBeamCandidateEdges(List<StairImportedEdge> edges)
	{
		List<StairImportedEdge> list = edges.Where((StairImportedEdge edge) => !edges.Any((StairImportedEdge other) => other != edge && SamePoint(other.Start, edge.End) && SamePoint(other.End, edge.Start))).ToList();
		List<StairImportedEdge> original = list.Select((StairImportedEdge edge) => new StairImportedEdge
		{
			Start = edge.Start,
			End = edge.End,
			StructureTopMm = edge.StructureTopMm,
			StartTopMm = edge.StartTopMm,
			EndTopMm = edge.EndTopMm,
			OutwardX = edge.OutwardX,
			OutwardY = edge.OutwardY
		}).ToList();
		List<StairImportedEdge> list2 = MergeCollinearBeamEdges(list);
		foreach (StairImportedEdge item in list2)
		{
			BuildBeamTopProfile(item, original);
		}
		return list2;
	}

	private static void BuildBeamTopProfile(StairImportedEdge edge, List<StairImportedEdge> original)
	{
		double lengthMm = edge.LengthMm;
		if (!(lengthMm >= 1.0))
		{
			return;
		}
		double num = (edge.End.X - edge.Start.X) / lengthMm;
		double num2 = (edge.End.Y - edge.Start.Y) / lengthMm;
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		foreach (StairImportedEdge item in original)
		{
			if (!(Math.Abs(item.OutwardX * edge.OutwardY - item.OutwardY * edge.OutwardX) > 0.02) && !(item.OutwardX * edge.OutwardX + item.OutwardY * edge.OutwardY < 0.0))
			{
				double num3 = (item.Start.X - edge.Start.X) * num + (item.Start.Y - edge.Start.Y) * num2;
				double num4 = (item.End.X - edge.Start.X) * num + (item.End.Y - edge.Start.Y) * num2;
				if (!(Math.Abs((item.Start.X - edge.Start.X) * (0.0 - num2) + (item.Start.Y - edge.Start.Y) * num) > 1.0) && !(Math.Min(num3, num4) < -1.0) && !(Math.Max(num3, num4) > lengthMm + 1.0))
				{
					list.Add(new StairPlanPoint(num3, item.StartTopMm));
					list.Add(new StairPlanPoint(num4, item.EndTopMm));
				}
			}
		}
		edge.TopProfile = BuildBeamTopPolyline(list.OrderBy((StairPlanPoint point) => point.X).ToList());
		if (edge.TopProfile.Count < 2)
		{
			edge.TopProfile = new List<StairPlanPoint>
			{
				new StairPlanPoint(0.0, edge.StructureTopMm),
				new StairPlanPoint(lengthMm, edge.StructureTopMm)
			};
		}
	}

	private static List<StairImportedEdge> MergeCollinearBeamEdges(List<StairImportedEdge> edges)
	{
		bool flag;
		do
		{
			flag = false;
			for (int i = 0; i < edges.Count; i++)
			{
				if (flag)
				{
					break;
				}
				for (int j = i + 1; j < edges.Count && !flag; j++)
				{
					if (!(Math.Abs(edges[i].OutwardX * edges[j].OutwardY - edges[i].OutwardY * edges[j].OutwardX) <= 0.02) || edges[i].OutwardX * edges[j].OutwardX + edges[i].OutwardY * edges[j].OutwardY < 0.0)
					{
						continue;
					}
					if (!SamePoint(edges[i].End, edges[j].Start))
					{
						if (!SamePoint(edges[j].End, edges[i].Start))
						{
							continue;
						}
						edges[i].Start = edges[j].Start;
					}
					else
					{
						edges[i].End = edges[j].End;
					}
					edges[i].StructureTopMm = Math.Max(edges[i].StructureTopMm, edges[j].StructureTopMm);
					edges.RemoveAt(j);
					flag = true;
				}
			}
		}
		while (flag);
		return edges;
	}

	private static bool SamePoint(StairPlanPoint first, StairPlanPoint second)
	{
		if (Math.Abs(first.X - second.X) >= 0.5)
		{
			return false;
		}
		return Math.Abs(first.Y - second.Y) < 0.5;
	}

	public static List<StairPlanPoint> BuildBeamTopPolyline(List<StairPlanPoint> breaks)
	{
		var list = (from point in breaks
			group point by Math.Round(point.X, 1) into @group
			orderby @group.Key
			select new
			{
				Station = @group.Key,
				Low = @group.Min((StairPlanPoint point) => point.Y),
				High = @group.Max((StairPlanPoint point) => point.Y)
			}).ToList();
		List<StairPlanPoint> list2 = new List<StairPlanPoint>();
		for (int num = 0; num < list.Count; num++)
		{
			var anon = list[num];
			if (anon.High - anon.Low > 0.5)
			{
				bool flag;
				if (list2.Count <= 0)
				{
					if (num + 1 >= list.Count)
					{
						flag = true;
					}
					else
					{
						double high = list[num + 1].High;
						flag = Math.Abs(anon.High - high) <= Math.Abs(anon.Low - high);
					}
				}
				else
				{
					double y = list2[list2.Count - 1].Y;
					flag = Math.Abs(anon.Low - y) <= Math.Abs(anon.High - y);
				}
				list2.Add(new StairPlanPoint(anon.Station, (!flag) ? anon.High : anon.Low));
				list2.Add(new StairPlanPoint(anon.Station, (!flag) ? anon.Low : anon.High));
			}
			else
			{
				list2.Add(new StairPlanPoint(anon.Station, anon.High));
			}
		}
		return list2;
	}

	public double GetDistanceFromRiserFaceMm(int index, StairPlanPoint point)
	{
		if (TryGetRiserFaceFrame(index, out var faceMid, out var normalX, out var normalY))
		{
			return (point.X - faceMid.X) * normalX + (point.Y - faceMid.Y) * normalY;
		}
		return 0.0;
	}

	public IReadOnlyList<StairPlanPoint> GetIntervalPolygonStartPart(int index, double depthMm)
	{
		IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
		if (!(depthMm > 0.01) || intervalPolygon.Count < 3)
		{
			return new List<StairPlanPoint>();
		}
		if (TryGetRiserFaceFrame(index, out var faceMid, out var normalX, out var normalY))
		{
			StairPlanPoint pointOnPlane = new StairPlanPoint(faceMid.X + normalX * depthMm, faceMid.Y + normalY * depthMm);
			List<StairPlanPoint> list = ClipByHalfPlane(intervalPolygon, pointOnPlane, 0.0 - normalX, 0.0 - normalY);
			if (list.Count >= 3)
			{
				return list;
			}
			return new List<StairPlanPoint>();
		}
		return new List<StairPlanPoint>();
	}

	public IReadOnlyList<StairPlanPoint> GetIntervalPolygonAfterPart(int index, double depthMm)
	{
		IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
		if (intervalPolygon.Count >= 3)
		{
			if (depthMm > 0.01)
			{
				if (TryGetRiserFaceFrame(index, out var faceMid, out var normalX, out var normalY))
				{
					StairPlanPoint pointOnPlane = new StairPlanPoint(faceMid.X + normalX * depthMm, faceMid.Y + normalY * depthMm);
					List<StairPlanPoint> list = ClipByHalfPlane(intervalPolygon, pointOnPlane, normalX, normalY);
					if (list.Count >= 3)
					{
						return list;
					}
					return new List<StairPlanPoint>();
				}
				return new List<StairPlanPoint>();
			}
			return intervalPolygon;
		}
		return new List<StairPlanPoint>();
	}

	public StairLandingSlab BuildStepConnector(int landingIntervalIndex, double waistMm, double mortarMm, double treadFinishMm, double fallbackRiserMm)
	{
		int num = landingIntervalIndex - 1;
		if (!IsFlatInterval(landingIntervalIndex) || num < 0)
		{
			return null;
		}
		if (!IsFlatInterval(num))
		{
			return null;
		}
		if (!(waistMm > 1.0))
		{
			return null;
		}
		double num2 = GetFlatIntervalStructureTopMm(num, fallbackRiserMm) - treadFinishMm;
		double num3 = GetFlatIntervalStructureTopMm(landingIntervalIndex, fallbackRiserMm) - treadFinishMm;
		if (num3 - num2 > 0.5)
		{
			StairPlanDivision stairPlanDivision = Divisions[landingIntervalIndex];
			double num4 = stairPlanDivision.End.X - stairPlanDivision.Start.X;
			double num5 = stairPlanDivision.End.Y - stairPlanDivision.Start.Y;
			double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
			if (num6 > 1.0)
			{
				double num7 = (0.0 - num5) / num6;
				double num8 = num4 / num6;
				StairPlanPoint midPoint = stairPlanDivision.MidPoint;
				StairPlanPoint midPoint2 = Divisions[landingIntervalIndex + 1].MidPoint;
				if ((midPoint2.X - midPoint.X) * num7 + (midPoint2.Y - midPoint.Y) * num8 < 0.0)
				{
					num7 = 0.0 - num7;
					num8 = 0.0 - num8;
				}
				double num9 = Math.Min(waistMm, Math.Max(1.0, GetIntervalRunMm(landingIntervalIndex) * 0.9));
				List<StairPlanPoint> list = new List<StairPlanPoint>
				{
					new StairPlanPoint(stairPlanDivision.Start.X, stairPlanDivision.Start.Y),
					new StairPlanPoint(stairPlanDivision.End.X, stairPlanDivision.End.Y),
					new StairPlanPoint(stairPlanDivision.End.X + num7 * num9, stairPlanDivision.End.Y + num8 * num9),
					new StairPlanPoint(stairPlanDivision.Start.X + num7 * num9, stairPlanDivision.Start.Y + num8 * num9)
				};
				double element = num2 - mortarMm - waistMm;
				double element2 = num3 - mortarMm;
				List<double> list2 = Enumerable.Repeat(element, 4).ToList();
				List<double> list3 = Enumerable.Repeat(element2, 4).ToList();
				if (!(SignedArea(list) >= 0.0))
				{
					list.Reverse();
					list2.Reverse();
					list3.Reverse();
				}
				return new StairLandingSlab
				{
					LandingIntervalIndex = landingIntervalIndex,
					LowerIntervalIndex = num,
					DepthMm = num9,
					Polygon = list,
					BottomElevationsMm = list2,
					TopElevationsMm = list3
				};
			}
			return null;
		}
		return null;
	}

	public IEnumerable<StairLandingSlab> BuildLandingConnectors(double waistMm, double mortarMm, double treadFinishMm, double fallbackRiserMm)
	{
		foreach (int item in Enumerable.Range(0, IntervalCount).Where(IsFlatInterval))
		{
			StairLandingSlab stairLandingSlab = BuildLandingTransition(item, waistMm, mortarMm, treadFinishMm, fallbackRiserMm) ?? BuildStepConnector(item, waistMm, mortarMm, treadFinishMm, fallbackRiserMm);
			if (stairLandingSlab != null)
			{
				yield return stairLandingSlab;
			}
		}
	}

	private bool TryGetRiserFaceFrame(int index, out StairPlanPoint faceMid, out double normalX, out double normalY)
	{
		faceMid = null;
		normalX = 0.0;
		normalY = 0.0;
		if (index < 0 || index >= IntervalCount)
		{
			return false;
		}
		StairPlanDivision stairPlanDivision = Divisions[index];
		double num = stairPlanDivision.End.X - stairPlanDivision.Start.X;
		double num2 = stairPlanDivision.End.Y - stairPlanDivision.Start.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			faceMid = stairPlanDivision.MidPoint;
			normalX = (0.0 - num2) / num3;
			normalY = num / num3;
			IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
			if (intervalPolygon != null && intervalPolygon.Count >= 3)
			{
				double num4 = intervalPolygon.Average((StairPlanPoint p) => p.X);
				double num5 = intervalPolygon.Average((StairPlanPoint p) => p.Y);
				double num6 = num4 - faceMid.X;
				double num7 = num5 - faceMid.Y;
				double num8 = normalX * num6 + normalY * num7;
				if (!(Math.Abs(num8) <= 0.001))
				{
					if (num8 < 0.0)
					{
						normalX = 0.0 - normalX;
						normalY = 0.0 - normalY;
					}
					return true;
				}
			}
			if (index + 1 < Divisions.Count)
			{
				StairPlanPoint midPoint = Divisions[index + 1].MidPoint;
				double num9 = midPoint.X - faceMid.X;
				double num10 = midPoint.Y - faceMid.Y;
				if (normalX * num9 + normalY * num10 < 0.0)
				{
					normalX = 0.0 - normalX;
					normalY = 0.0 - normalY;
				}
			}
			return true;
		}
		return false;
	}

	public IReadOnlyList<StairPlanPoint> GetIntervalPolygonSetBack(int index, double setBackMm)
	{
		IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
		if (!(setBackMm > 0.01) || intervalPolygon.Count < 3)
		{
			return intervalPolygon;
		}
		if (TryGetRiserFaceFrame(index, out var faceMid, out var normalX, out var normalY))
		{
			StairPlanPoint pointOnPlane = new StairPlanPoint(faceMid.X + normalX * setBackMm, faceMid.Y + normalY * setBackMm);
			List<StairPlanPoint> list = ClipByHalfPlane(intervalPolygon, pointOnPlane, normalX, normalY);
			if (list.Count >= 3)
			{
				return list;
			}
			return intervalPolygon;
		}
		return intervalPolygon;
	}

	public IReadOnlyList<StairPlanPoint> GetIntervalPolygonWithNosing(int index, double nosingMm)
	{
		IReadOnlyList<StairPlanPoint> intervalPolygon = GetIntervalPolygon(index);
		if (!(nosingMm > 0.01) || intervalPolygon.Count < 3)
		{
			return intervalPolygon;
		}
		if (TryGetRiserFaceFrame(index, out var faceMid, out var normalX, out var normalY))
		{
			List<StairPlanPoint> list = new List<StairPlanPoint>(intervalPolygon.Count);
			{
				foreach (StairPlanPoint item in intervalPolygon)
				{
					double value = (item.X - faceMid.X) * normalX + (item.Y - faceMid.Y) * normalY;
					list.Add((Math.Abs(value) > 0.5) ? new StairPlanPoint(item.X, item.Y) : new StairPlanPoint(item.X - normalX * nosingMm, item.Y - normalY * nosingMm));
				}
				return list;
			}
		}
		return intervalPolygon;
	}

	public StairPolygonVolume BuildTreadFinishLayer(int index, double treadFinishMm, double nosingMm, double fallbackRiserMm)
	{
		if (index < 0 || index >= IntervalCount || treadFinishMm <= 0.01)
		{
			return null;
		}
		double divisionElevationMm = GetDivisionElevationMm(index + 1, fallbackRiserMm);
		return new StairPolygonVolume
		{
			Polygon = (from point in GetIntervalPolygonWithNosing(index, nosingMm)
				select new StairPlanPoint(point.X, point.Y)).ToList(),
			BottomMm = divisionElevationMm - treadFinishMm,
			TopMm = divisionElevationMm
		};
	}

	public StairPolygonVolume BuildRiserFinishLayer(int index, double riserFinishMm, double treadFinishMm, double fallbackRiserMm)
	{
		if (index < 0 || index >= IntervalCount || riserFinishMm <= 0.01)
		{
			return null;
		}
		if (IntervalHasRise(index))
		{
			if (TryGetRiserFaceFrame(index, out var _, out var normalX, out var normalY))
			{
				double num = GetDivisionElevationMm(index, fallbackRiserMm) - treadFinishMm;
				double num2 = GetDivisionElevationMm(index + 1, fallbackRiserMm) - treadFinishMm;
				if (num2 - num > 0.01)
				{
					StairPlanDivision stairPlanDivision = Divisions[index];
					List<StairPlanPoint> list = new List<StairPlanPoint>
					{
						new StairPlanPoint(stairPlanDivision.Start.X, stairPlanDivision.Start.Y),
						new StairPlanPoint(stairPlanDivision.End.X, stairPlanDivision.End.Y),
						new StairPlanPoint(stairPlanDivision.End.X + normalX * riserFinishMm, stairPlanDivision.End.Y + normalY * riserFinishMm),
						new StairPlanPoint(stairPlanDivision.Start.X + normalX * riserFinishMm, stairPlanDivision.Start.Y + normalY * riserFinishMm)
					};
					if (SignedArea(list) < 0.0)
					{
						list.Reverse();
					}
					return new StairPolygonVolume
					{
						Polygon = list,
						BottomMm = num,
						TopMm = num2
					};
				}
				return null;
			}
			return null;
		}
		return null;
	}

	private static List<StairPlanPoint> ClipByHalfPlane(IReadOnlyList<StairPlanPoint> polygon, StairPlanPoint pointOnPlane, double keepX, double keepY)
	{
		List<StairPlanPoint> list = new List<StairPlanPoint>();
		for (int i = 0; i < polygon.Count; i++)
		{
			StairPlanPoint stairPlanPoint = polygon[i];
			StairPlanPoint stairPlanPoint2 = polygon[(i + 1) % polygon.Count];
			double num = (stairPlanPoint.X - pointOnPlane.X) * keepX + (stairPlanPoint.Y - pointOnPlane.Y) * keepY;
			double num2 = (stairPlanPoint2.X - pointOnPlane.X) * keepX + (stairPlanPoint2.Y - pointOnPlane.Y) * keepY;
			bool flag = num >= -0.001;
			bool flag2 = num2 >= -0.001;
			if (flag)
			{
				list.Add(new StairPlanPoint(stairPlanPoint.X, stairPlanPoint.Y));
			}
			if (flag != flag2)
			{
				double num3 = num - num2;
				if (!(Math.Abs(num3) <= 0.001))
				{
					double num4 = num / num3;
					list.Add(new StairPlanPoint(stairPlanPoint.X + (stairPlanPoint2.X - stairPlanPoint.X) * num4, stairPlanPoint.Y + (stairPlanPoint2.Y - stairPlanPoint.Y) * num4));
				}
			}
		}
		return list;
	}

	public double TypicalTreadMm()
	{
		List<double> list = new List<double>();
		for (int i = 0; i < IntervalCount; i++)
		{
			if (!IsLandingInterval(i))
			{
				list.Add(GetIntervalRunMm(i));
			}
		}
		if (list.Count != 0)
		{
			list.Sort();
			return list[list.Count / 2];
		}
		return 300.0;
	}

	public double TypicalWidthMm()
	{
		List<double> list = (from value in Divisions
			select value.LengthMm into value
			where value > 1.0
			orderby value
			select value).ToList();
		if (list.Count == 0)
		{
			return 1200.0;
		}
		return list[list.Count / 2];
	}

	public int EstimateFlightCount()
	{
		if (Divisions.Count >= 3)
		{
			int num = 1;
			double? num2 = null;
			for (int i = 0; i < IntervalCount; i++)
			{
				if (!IsFlatInterval(i))
				{
					StairPlanPoint midPoint = Divisions[i].MidPoint;
					StairPlanPoint midPoint2 = Divisions[i + 1].MidPoint;
					double num3 = Math.Atan2(midPoint2.Y - midPoint.Y, midPoint2.X - midPoint.X);
					if (num2.HasValue && AngleDifference(num2.Value, num3) > Math.PI / 6.0)
					{
						num++;
					}
					num2 = num3;
				}
			}
			return Math.Max(1, num);
		}
		return 1;
	}

	public void GetBounds(out double minX, out double minY, out double maxX, out double maxY)
	{
		IEnumerable<StairPlanPoint> source = Divisions.SelectMany((StairPlanDivision value) => new StairPlanPoint[2] { value.Start, value.End });
		minX = source.Min((StairPlanPoint value) => value.X);
		minY = source.Min((StairPlanPoint value) => value.Y);
		maxX = source.Max((StairPlanPoint value) => value.X);
		maxY = source.Max((StairPlanPoint value) => value.Y);
	}

	internal static double SignedArea(IReadOnlyList<StairPlanPoint> points)
	{
		double num = 0.0;
		for (int i = 0; i < points.Count; i++)
		{
			StairPlanPoint stairPlanPoint = points[i];
			StairPlanPoint stairPlanPoint2 = points[(i + 1) % points.Count];
			num += stairPlanPoint.X * stairPlanPoint2.Y - stairPlanPoint2.X * stairPlanPoint.Y;
		}
		return num / 2.0;
	}

	private static bool SegmentsIntersect(StairPlanPoint a1, StairPlanPoint a2, StairPlanPoint b1, StairPlanPoint b2)
	{
		double num = Cross(a1, a2, b1);
		double num2 = Cross(a1, a2, b2);
		double num3 = Cross(b1, b2, a1);
		double num4 = Cross(b1, b2, a2);
		if ((num <= 0.0 || !(num2 < 0.0)) && (num >= 0.0 || !(num2 > 0.0)))
		{
			return false;
		}
		if (num3 <= 0.0 || num4 >= 0.0)
		{
			if (num3 >= 0.0)
			{
				return false;
			}
			return num4 > 0.0;
		}
		return true;
	}

	private static double Cross(StairPlanPoint origin, StairPlanPoint first, StairPlanPoint second)
	{
		return (first.X - origin.X) * (second.Y - origin.Y) - (first.Y - origin.Y) * (second.X - origin.X);
	}

	private static double Distance(StairPlanPoint first, StairPlanPoint second)
	{
		return Math.Sqrt(Math.Pow(second.X - first.X, 2.0) + Math.Pow(second.Y - first.Y, 2.0));
	}

	private static double AngleDifference(double first, double second)
	{
		double num = Math.Abs(first - second) % (Math.PI * 2.0);
		if (!(num <= Math.PI))
		{
			return Math.PI * 2.0 - num;
		}
		return num;
	}

	internal static bool NP8Gh9rCzjA7Xy9Ddv0x()
	{
		return kbbKhgrCtpuojuXKnAAV == null;
	}
}
