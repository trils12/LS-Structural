using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class WinderSketchRecognizer
{
	private struct K3k4w6hxWQ61rwJGlN83(StairPlanPoint stairPlanPoint_0) : IEquatable<K3k4w6hxWQ61rwJGlN83>, IComparable<K3k4w6hxWQ61rwJGlN83>
	{
		[CompilerGenerated]
		private readonly long fmOhx81SW3t = (long)Math.Round(stairPlanPoint_0.X / 0.1);

		[CompilerGenerated]
		private readonly long nGQhx597xyK = (long)Math.Round(stairPlanPoint_0.Y / 0.1);

		internal static object TgDTisywB68axyCTAlXP;

		private readonly long X
		{
			[CompilerGenerated]
			get
			{
				return fmOhx81SW3t;
			}
		}

		private readonly long Y
		{
			[CompilerGenerated]
			get
			{
				return nGQhx597xyK;
			}
		}

		public int CompareTo(K3k4w6hxWQ61rwJGlN83 other)
		{
			int num = X.CompareTo(other.X);
			if (num != 0)
			{
				return num;
			}
			return Y.CompareTo(other.Y);
		}

		public bool Equals(K3k4w6hxWQ61rwJGlN83 other)
		{
			if (X != other.X)
			{
				return false;
			}
			return Y == other.Y;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is K3k4w6hxWQ61rwJGlN83 other))
			{
				return false;
			}
			return Equals(other);
		}

		public override int GetHashCode()
		{
			return (X.GetHashCode() * 397) ^ Y.GetHashCode();
		}

		internal static bool aNUvKNywGwyE0PxuOXk6()
		{
			return TgDTisywB68axyCTAlXP == null;
		}
	}

	private struct i8enK1hxuFPtEb5J91r6 : IEquatable<i8enK1hxuFPtEb5J91r6>
	{
		[CompilerGenerated]
		private readonly K3k4w6hxWQ61rwJGlN83 GSohx1iVTEJ;

		[CompilerGenerated]
		private readonly K3k4w6hxWQ61rwJGlN83 RoJhx7EfUQw;

		internal static object khtTcByww9F07SOy5Yix;

		private readonly K3k4w6hxWQ61rwJGlN83 Start
		{
			[CompilerGenerated]
			get
			{
				return GSohx1iVTEJ;
			}
		}

		private readonly K3k4w6hxWQ61rwJGlN83 End
		{
			[CompilerGenerated]
			get
			{
				return RoJhx7EfUQw;
			}
		}

		public i8enK1hxuFPtEb5J91r6(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
		{
			K3k4w6hxWQ61rwJGlN83 k3k4w6hxWQ61rwJGlN = new K3k4w6hxWQ61rwJGlN83(stairPlanPoint_0);
			K3k4w6hxWQ61rwJGlN83 k3k4w6hxWQ61rwJGlN2 = new K3k4w6hxWQ61rwJGlN83(stairPlanPoint_1);
			if (k3k4w6hxWQ61rwJGlN.CompareTo(k3k4w6hxWQ61rwJGlN2) > 0)
			{
				GSohx1iVTEJ = k3k4w6hxWQ61rwJGlN2;
				RoJhx7EfUQw = k3k4w6hxWQ61rwJGlN;
			}
			else
			{
				GSohx1iVTEJ = k3k4w6hxWQ61rwJGlN;
				RoJhx7EfUQw = k3k4w6hxWQ61rwJGlN2;
			}
		}

		public bool Equals(i8enK1hxuFPtEb5J91r6 other)
		{
			if (!Start.Equals(other.Start))
			{
				return false;
			}
			return End.Equals(other.End);
		}

		public override bool Equals(object obj)
		{
			if (!(obj is i8enK1hxuFPtEb5J91r6 other))
			{
				return false;
			}
			return Equals(other);
		}

		public override int GetHashCode()
		{
			return (Start.GetHashCode() * 397) ^ End.GetHashCode();
		}

		internal static bool bo58lHywQVcmCEUUXEuQ()
		{
			return khtTcByww9F07SOy5Yix == null;
		}
	}

	internal static object qjcpTVrLLVeX2OgwSa5T;

	public static StairSketchData G8ecYrmlLPB(StairImportedPlan stairImportedPlan_0, int int_0)
	{
		if (stairImportedPlan_0 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (int_0 < 2 || stairImportedPlan_0.Divisions == null || stairImportedPlan_0.Divisions.Count != int_0 + 1)
		{
			throw new InvalidOperationException("Số đường chia bậc rẻ quạt không khớp tổng số cổ bậc.");
		}
		StairImportedPlan stairImportedPlan = SNfcYXnXCVE(stairImportedPlan_0, out var list_);
		if (stairImportedPlan.Divisions.Count == int_0 + 1)
		{
			stairImportedPlan.Divisions.RemoveAt(stairImportedPlan.Divisions.Count - 1);
		}
		List<StairSketchCurve> list = kw3cYIPhIQj(stairImportedPlan);
		Qf7cYyIGJEr(list, stairImportedPlan.Divisions[0].Start, stairImportedPlan.Divisions[0].End, "Không nhận diện được mép đầu của vế rẻ quạt.");
		StairPlanDivision stairPlanDivision = stairImportedPlan.Divisions[stairImportedPlan.Divisions.Count - 1];
		Qf7cYyIGJEr(list, stairPlanDivision.Start, stairPlanDivision.End, "Không nhận diện được mép cuối của vế rẻ quạt.");
		List<List<StairSketchCurve>> list2 = vmRcYSRsZhO(list);
		if (list2.Count == 2)
		{
			StairSketchData stairSketchData = new StairSketchData();
			for (int i = 0; i < int_0; i++)
			{
				StairPlanDivision stairPlanDivision2 = stairImportedPlan.Divisions[i];
				SavcYpmGuFH(stairSketchData.Risers, stairPlanDivision2.Start, stairPlanDivision2.End, "Sketch rẻ quạt có cổ bậc trùng nhau hoặc bằng 0.");
			}
			jjBcY1fc1ig(list2, stairSketchData.Risers, list_, 5.0);
			OsbcYWt506d(list2, stairSketchData.Risers[0], stairSketchData.Risers[stairSketchData.Risers.Count - 1]);
			foreach (List<StairSketchCurve> item in list2)
			{
				stairSketchData.Boundaries.AddRange(item);
			}
			ehQcYoB9cTA(stairSketchData, stairImportedPlan.WinderIntervalIndices, list_, stairImportedPlan_0.SourceStairWidthMm / 2.0);
			lBUcYF27JYD(stairSketchData.Paths);
			Validate(stairImportedPlan, stairSketchData, list2, int_0);
			return stairSketchData;
		}
		throw new InvalidOperationException("Sketch rẻ quạt phải có đúng hai chuỗi đường biên liên tục.");
	}

	private static StairImportedPlan SNfcYXnXCVE(StairImportedPlan stairImportedPlan_0, out List<StairPlanPoint> list_0)
	{
		StairImportedPlan Nx9hmMtC7jV = new StairImportedPlan
		{
			SourceKind = stairImportedPlan_0.SourceKind,
			SourceActualRiserMm = stairImportedPlan_0.SourceActualRiserMm,
			SourceActualTreadMm = stairImportedPlan_0.SourceActualTreadMm,
			SourceStairWidthMm = stairImportedPlan_0.SourceStairWidthMm,
			SourceFlightCount = stairImportedPlan_0.SourceFlightCount,
			WinderIntervalIndices = ((stairImportedPlan_0.WinderIntervalIndices == null) ? new List<int>() : new List<int>(stairImportedPlan_0.WinderIntervalIndices))
		};
		Nx9hmMtC7jV.Divisions = stairImportedPlan_0.Divisions.Select(ktCcY0cYu5t).ToList();
		list_0 = new List<StairPlanPoint>();
		List<int> list = (from index in Nx9hmMtC7jV.WinderIntervalIndices.Where((int index) => index >= 0 && index < Nx9hmMtC7jV.IntervalCount).Distinct()
			orderby index
			select index).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list[num];
			int num3 = num2;
			while (num + 1 < list.Count && list[num + 1] == num3 + 1)
			{
				num++;
				num3 = list[num];
			}
			int num4 = num3 + 1;
			if (!nCrcYf1Pftc(Nx9hmMtC7jV.Divisions[num2], Nx9hmMtC7jV.Divisions[num4], out var lUShmxWAGCt))
			{
				throw new InvalidOperationException("Không xác định được tâm của cụm bậc rẻ quạt.");
			}
			if (!list_0.Any((StairPlanPoint item) => Distance(item, lUShmxWAGCt) <= 0.5))
			{
				list_0.Add(lUShmxWAGCt);
			}
			if (num2 > 0)
			{
				RsIcY2rfVrb(Nx9hmMtC7jV.Divisions[num2], Nx9hmMtC7jV.Divisions[num2 - 1].MidPoint, 5.0);
			}
			if (num4 + 1 < Nx9hmMtC7jV.Divisions.Count)
			{
				RsIcY2rfVrb(Nx9hmMtC7jV.Divisions[num4], Nx9hmMtC7jV.Divisions[num4 + 1].MidPoint, 5.0);
			}
		}
		return Nx9hmMtC7jV;
	}

	private static StairPlanDivision ktCcY0cYu5t(StairPlanDivision stairPlanDivision_0)
	{
		return new StairPlanDivision
		{
			Start = Copy(stairPlanDivision_0.Start),
			End = Copy(stairPlanDivision_0.End),
			SourceUniqueId = stairPlanDivision_0.SourceUniqueId,
			ElevationMm = stairPlanDivision_0.ElevationMm
		};
	}

	private static void RsIcY2rfVrb(StairPlanDivision stairPlanDivision_0, StairPlanPoint stairPlanPoint_0, double double_0)
	{
		StairPlanPoint midPoint = stairPlanDivision_0.MidPoint;
		double num = stairPlanPoint_0.X - midPoint.X;
		double num2 = stairPlanPoint_0.Y - midPoint.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 > 0.5)
		{
			double num4 = num / num3 * double_0;
			double num5 = num2 / num3 * double_0;
			stairPlanDivision_0.Start = new StairPlanPoint(stairPlanDivision_0.Start.X + num4, stairPlanDivision_0.Start.Y + num5);
			stairPlanDivision_0.End = new StairPlanPoint(stairPlanDivision_0.End.X + num4, stairPlanDivision_0.End.Y + num5);
		}
	}

	private static bool nCrcYf1Pftc(StairPlanDivision stairPlanDivision_0, StairPlanDivision stairPlanDivision_1, out StairPlanPoint stairPlanPoint_0)
	{
		stairPlanPoint_0 = null;
		double num = stairPlanDivision_0.End.X - stairPlanDivision_0.Start.X;
		double num2 = stairPlanDivision_0.End.Y - stairPlanDivision_0.Start.Y;
		double secondX = stairPlanDivision_1.End.X - stairPlanDivision_1.Start.X;
		double secondY = stairPlanDivision_1.End.Y - stairPlanDivision_1.Start.Y;
		double num3 = Cross(num, num2, secondX, secondY);
		if (Math.Abs(num3) > 1E-09)
		{
			double firstX = stairPlanDivision_1.Start.X - stairPlanDivision_0.Start.X;
			double firstY = stairPlanDivision_1.Start.Y - stairPlanDivision_0.Start.Y;
			double num4 = Cross(firstX, firstY, secondX, secondY) / num3;
			stairPlanPoint_0 = new StairPlanPoint(stairPlanDivision_0.Start.X + num * num4, stairPlanDivision_0.Start.Y + num2 * num4);
			return true;
		}
		return false;
	}

	private static List<StairSketchCurve> kw3cYIPhIQj(StairImportedPlan stairImportedPlan_0)
	{
		Dictionary<i8enK1hxuFPtEb5J91r6, StairSketchCurve> dictionary = new Dictionary<i8enK1hxuFPtEb5J91r6, StairSketchCurve>();
		for (int i = 0; i < stairImportedPlan_0.IntervalCount; i++)
		{
			IReadOnlyList<StairPlanPoint> intervalPolygon = stairImportedPlan_0.GetIntervalPolygon(i);
			if (intervalPolygon == null || intervalPolygon.Count < 3)
			{
				throw new InvalidOperationException("Có ô bậc rẻ quạt không tạo được đa giác.");
			}
			for (int j = 0; j < intervalPolygon.Count; j++)
			{
				StairPlanPoint stairPlanPoint = intervalPolygon[j];
				StairPlanPoint stairPlanPoint2 = intervalPolygon[(j + 1) % intervalPolygon.Count];
				if (Distance(stairPlanPoint, stairPlanPoint2) > 0.5)
				{
					i8enK1hxuFPtEb5J91r6 key = new i8enK1hxuFPtEb5J91r6(stairPlanPoint, stairPlanPoint2);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, B2ycdUk7xrL(stairPlanPoint, stairPlanPoint2));
					}
					else
					{
						dictionary.Remove(key);
					}
				}
			}
		}
		if (dictionary.Count < 4)
		{
			throw new InvalidOperationException("Không tách được đường bao ngoài của thang rẻ quạt.");
		}
		return dictionary.Values.ToList();
	}

	private static void Qf7cYyIGJEr(List<StairSketchCurve> list_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, string string_0)
	{
		i8enK1hxuFPtEb5J91r6 XIChmjuKywj = new i8enK1hxuFPtEb5J91r6(stairPlanPoint_0, stairPlanPoint_1);
		int num = list_0.FindIndex((StairSketchCurve edge) => new i8enK1hxuFPtEb5J91r6(edge.Start, edge.End).Equals(XIChmjuKywj));
		if (num < 0)
		{
			throw new InvalidOperationException(string_0);
		}
		list_0.RemoveAt(num);
	}

	private static List<List<StairSketchCurve>> vmRcYSRsZhO(IReadOnlyList<StairSketchCurve> ireadOnlyList_0)
	{
		List<StairSketchCurve> list = new List<StairSketchCurve>(ireadOnlyList_0);
		List<List<StairSketchCurve>> list2 = new List<List<StairSketchCurve>>();
		while (list.Count > 0)
		{
			Dictionary<K3k4w6hxWQ61rwJGlN83, int> w32hxKgtECe = dHlcYdFYpU7(list);
			StairSketchCurve stairSketchCurve = list.FirstOrDefault((StairSketchCurve edge) => w32hxKgtECe[new K3k4w6hxWQ61rwJGlN83(edge.Start)] == 1 || w32hxKgtECe[new K3k4w6hxWQ61rwJGlN83(edge.End)] == 1);
			if (stairSketchCurve != null)
			{
				StairPlanPoint F9LhxESOWCK = ((w32hxKgtECe[new K3k4w6hxWQ61rwJGlN83(stairSketchCurve.Start)] != 1) ? Copy(stairSketchCurve.End) : Copy(stairSketchCurve.Start));
				List<StairSketchCurve> list3 = new List<StairSketchCurve>();
				while (true)
				{
					int num = list.FindIndex((StairSketchCurve edge) => tGycdLpsDqa(edge.Start, F9LhxESOWCK) || tGycdLpsDqa(edge.End, F9LhxESOWCK));
					if (num < 0)
					{
						break;
					}
					StairSketchCurve stairSketchCurve2 = list[num];
					list.RemoveAt(num);
					StairPlanPoint stairPlanPoint = ((!tGycdLpsDqa(stairSketchCurve2.Start, F9LhxESOWCK)) ? stairSketchCurve2.Start : stairSketchCurve2.End);
					list3.Add(B2ycdUk7xrL(F9LhxESOWCK, stairPlanPoint));
					F9LhxESOWCK = Copy(stairPlanPoint);
				}
				if (list3.Count != 0)
				{
					list2.Add(list3);
					continue;
				}
				throw new InvalidOperationException("Đường biên rẻ quạt bị rời rạc.");
			}
			throw new InvalidOperationException("Đường biên rẻ quạt tạo thành vòng kín không hợp lệ.");
		}
		return list2;
	}

	private static void OsbcYWt506d(IList<List<StairSketchCurve>> ilist_0, StairSketchCurve stairSketchCurve_0, StairSketchCurve stairSketchCurve_1)
	{
		foreach (List<StairSketchCurve> item in ilist_0)
		{
			if (item.Count != 0)
			{
				bool flag = ehBcdVP7q4w(item[0].Start, stairSketchCurve_0);
				bool flag2 = ehBcdVP7q4w(item[item.Count - 1].End, stairSketchCurve_0);
				if (!flag & flag2)
				{
					W0ccY8pacyF(item);
				}
				if (!ehBcdVP7q4w(item[0].Start, stairSketchCurve_0) || !ehBcdVP7q4w(item[item.Count - 1].End, stairSketchCurve_1))
				{
					throw new InvalidOperationException("Đường biên rẻ quạt chưa nối đúng cổ bậc đầu và cuối.");
				}
				continue;
			}
			throw new InvalidOperationException("Đường biên rẻ quạt bị rỗng.");
		}
	}

	private static void W0ccY8pacyF(List<StairSketchCurve> list_0)
	{
		list_0.Reverse();
		foreach (StairSketchCurve item in list_0)
		{
			StairPlanPoint start = item.Start;
			item.Start = item.End;
			item.End = start;
		}
	}

	private static void T2TcY5Ys1OY(IEnumerable<StairSketchCurve> ienumerable_0, IReadOnlyList<StairSketchCurve> ireadOnlyList_0, IReadOnlyList<StairSketchCurve> ireadOnlyList_1)
	{
		foreach (StairSketchCurve item in ienumerable_0)
		{
			bool flag = ugEcYuZC2Nt(item.Start, ireadOnlyList_0);
			bool flag2 = ugEcYuZC2Nt(item.End, ireadOnlyList_0);
			bool flag3 = ugEcYuZC2Nt(item.Start, ireadOnlyList_1);
			bool flag4 = ugEcYuZC2Nt(item.End, ireadOnlyList_1);
			if (!(flag & flag4))
			{
				if (!(flag2 & flag3))
				{
					throw new InvalidOperationException("Không xác định được hướng thống nhất cho cổ bậc rẻ quạt.");
				}
				StairPlanPoint start = item.Start;
				item.Start = item.End;
				item.End = start;
			}
		}
	}

	private static bool ugEcYuZC2Nt(StairPlanPoint stairPlanPoint_0, IEnumerable<StairSketchCurve> ienumerable_0)
	{
		return ienumerable_0.Any((StairSketchCurve segment) => ehBcdVP7q4w(stairPlanPoint_0, segment));
	}

	private static void jjBcY1fc1ig(IList<List<StairSketchCurve>> ilist_0, IList<StairSketchCurve> ilist_1, IEnumerable<StairPlanPoint> ienumerable_0, double double_0)
	{
		if (double_0 > 0.5)
		{
			foreach (StairPlanPoint item in ienumerable_0)
			{
				if (!b1xcYaQ2El6(ilist_0, item, double_0, out var jqdoFVTs3ZCds60yM35U_))
				{
					throw new InvalidOperationException("Không tạo được biên trong cho góc bậc rẻ quạt.");
				}
				List<StairPlanPoint> list = new List<StairPlanPoint>();
				foreach (StairSketchCurve item2 in ilist_1)
				{
					bool flag = tGycdLpsDqa(item2.Start, item);
					bool flag2 = tGycdLpsDqa(item2.End, item);
					if (flag || flag2)
					{
						StairPlanPoint stairPlanPoint_ = ((!flag) ? item2.Start : item2.End);
						if (!y56cYKZQ2qT(item, stairPlanPoint_, jqdoFVTs3ZCds60yM35U_, out var yqMhxFicEAm))
						{
							throw new InvalidOperationException("Không cắt được cổ bậc rẻ quạt vào biên trong.");
						}
						if (!flag)
						{
							item2.End = yqMhxFicEAm;
						}
						else
						{
							item2.Start = yqMhxFicEAm;
						}
						if (!tGycdLpsDqa(yqMhxFicEAm, jqdoFVTs3ZCds60yM35U_.Start) && !tGycdLpsDqa(yqMhxFicEAm, jqdoFVTs3ZCds60yM35U_.End) && !list.Any((StairPlanPoint point) => tGycdLpsDqa(point, yqMhxFicEAm)))
						{
							list.Add(Copy(yqMhxFicEAm));
						}
					}
				}
				xAOcY712d0J(ilist_0, jqdoFVTs3ZCds60yM35U_, list);
			}
			return;
		}
		throw new InvalidOperationException("Bán kính bo góc bậc rẻ quạt không hợp lệ.");
	}

	private static void xAOcY712d0J(IEnumerable<List<StairSketchCurve>> ienumerable_0, StairSketchCurve stairSketchCurve_0, IEnumerable<StairPlanPoint> ienumerable_1)
	{
		List<StairPlanPoint> list = (ienumerable_1 ?? Enumerable.Empty<StairPlanPoint>()).OrderBy((StairPlanPoint point) => YWHcYq4Ij9F(stairSketchCurve_0, point)).ToList();
		if (list.Count != 0)
		{
			List<StairSketchCurve> list2 = ienumerable_0.FirstOrDefault((List<StairSketchCurve> chain) => chain.Contains(stairSketchCurve_0));
			if (list2 == null)
			{
				throw new InvalidOperationException("Không tìm thấy cung biên để chia tại cổ bậc rẻ quạt.");
			}
			int num = list2.IndexOf(stairSketchCurve_0);
			List<StairPlanPoint> list3 = new List<StairPlanPoint> { Copy(stairSketchCurve_0.Start) };
			list3.AddRange(list);
			list3.Add(Copy(stairSketchCurve_0.End));
			list2.RemoveAt(num);
			for (int num2 = 0; num2 < list3.Count - 1; num2++)
			{
				StairSketchCurve item = MQqcYOS0f4S(stairSketchCurve_0, list3[num2], list3[num2 + 1]);
				list2.Insert(num + num2, item);
			}
		}
	}

	private static StairSketchCurve MQqcYOS0f4S(StairSketchCurve stairSketchCurve_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
	{
		double num = YWHcYq4Ij9F(stairSketchCurve_0, stairPlanPoint_0);
		double num2 = YWHcYq4Ij9F(stairSketchCurve_0, stairPlanPoint_1);
		double num3 = (num + num2) / 2.0;
		bool flag = AcjcYgJ2Etb(stairSketchCurve_0);
		double num4 = Math.Atan2(stairSketchCurve_0.Start.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.Start.X - stairSketchCurve_0.ArcCenter.X);
		double num5 = (flag ? (num4 + num3) : (num4 - num3));
		double num6 = Distance(stairSketchCurve_0.ArcCenter, stairSketchCurve_0.Start);
		return new StairSketchCurve
		{
			Start = Copy(stairPlanPoint_0),
			End = Copy(stairPlanPoint_1),
			IsArc = true,
			ArcCenter = Copy(stairSketchCurve_0.ArcCenter),
			ArcPoint = new StairPlanPoint(stairSketchCurve_0.ArcCenter.X + Math.Cos(num5) * num6, stairSketchCurve_0.ArcCenter.Y + Math.Sin(num5) * num6)
		};
	}

	private static double YWHcYq4Ij9F(StairSketchCurve stairSketchCurve_0, StairPlanPoint stairPlanPoint_0)
	{
		double num = Math.Atan2(stairSketchCurve_0.Start.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.Start.X - stairSketchCurve_0.ArcCenter.X);
		double num2 = Math.Atan2(stairPlanPoint_0.Y - stairSketchCurve_0.ArcCenter.Y, stairPlanPoint_0.X - stairSketchCurve_0.ArcCenter.X);
		if (!AcjcYgJ2Etb(stairSketchCurve_0))
		{
			return udJcdsTxFis(num - num2);
		}
		return udJcdsTxFis(num2 - num);
	}

	private static bool AcjcYgJ2Etb(StairSketchCurve stairSketchCurve_0)
	{
		double num = Math.Atan2(stairSketchCurve_0.Start.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.Start.X - stairSketchCurve_0.ArcCenter.X);
		double num2 = Math.Atan2(stairSketchCurve_0.ArcPoint.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.ArcPoint.X - stairSketchCurve_0.ArcCenter.X);
		double num3 = Math.Atan2(stairSketchCurve_0.End.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.End.X - stairSketchCurve_0.ArcCenter.X);
		return udJcdsTxFis(num2 - num) <= udJcdsTxFis(num3 - num) + 1E-09;
	}

	private static bool b1xcYaQ2El6(IList<List<StairSketchCurve>> ilist_0, StairPlanPoint stairPlanPoint_0, double double_0, out StairSketchCurve stairSketchCurve_0)
	{
		stairSketchCurve_0 = null;
		foreach (List<StairSketchCurve> item in ilist_0)
		{
			for (int i = 0; i < item.Count - 1; i++)
			{
				StairSketchCurve stairSketchCurve = item[i];
				StairSketchCurve stairSketchCurve2 = item[i + 1];
				if (tGycdLpsDqa(stairSketchCurve.End, stairPlanPoint_0) && tGycdLpsDqa(stairSketchCurve2.Start, stairPlanPoint_0))
				{
					StairPlanPoint stairPlanPoint = hU5cYE0AcKb(stairPlanPoint_0, stairSketchCurve.Start);
					StairPlanPoint stairPlanPoint2 = hU5cYE0AcKb(stairPlanPoint_0, stairSketchCurve2.End);
					if (Math.Abs(stairPlanPoint.X * stairPlanPoint2.Y - stairPlanPoint.Y * stairPlanPoint2.X) > 0.1)
					{
						if (!(Distance(stairSketchCurve.Start, stairPlanPoint_0) + 0.5 >= double_0) || !(Distance(stairSketchCurve2.End, stairPlanPoint_0) + 0.5 >= double_0))
						{
							return false;
						}
						StairPlanPoint stairPlanPoint3 = new StairPlanPoint(stairPlanPoint_0.X + stairPlanPoint.X * double_0, stairPlanPoint_0.Y + stairPlanPoint.Y * double_0);
						StairPlanPoint stairPlanPoint4 = new StairPlanPoint(stairPlanPoint_0.X + stairPlanPoint2.X * double_0, stairPlanPoint_0.Y + stairPlanPoint2.Y * double_0);
						StairPlanPoint stairPlanPoint5 = new StairPlanPoint(stairPlanPoint_0.X + (stairPlanPoint.X + stairPlanPoint2.X) * double_0, stairPlanPoint_0.Y + (stairPlanPoint.Y + stairPlanPoint2.Y) * double_0);
						StairPlanPoint stairPlanPoint6 = hU5cYE0AcKb(stairPlanPoint5, stairPlanPoint_0);
						StairPlanPoint arcPoint = new StairPlanPoint(stairPlanPoint5.X + stairPlanPoint6.X * double_0, stairPlanPoint5.Y + stairPlanPoint6.Y * double_0);
						stairSketchCurve.End = stairPlanPoint3;
						stairSketchCurve2.Start = stairPlanPoint4;
						stairSketchCurve_0 = B2ycdUk7xrL(stairPlanPoint3, stairPlanPoint4);
						stairSketchCurve_0.IsArc = true;
						stairSketchCurve_0.ArcCenter = stairPlanPoint5;
						stairSketchCurve_0.ArcPoint = arcPoint;
						item.Insert(i + 1, stairSketchCurve_0);
						item.RemoveAll((StairSketchCurve segment) => !segment.IsArc && Distance(segment.Start, segment.End) <= 0.5);
						return true;
					}
					return false;
				}
			}
		}
		return false;
	}

	private static bool y56cYKZQ2qT(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, StairSketchCurve stairSketchCurve_0, out StairPlanPoint stairPlanPoint_2)
	{
		stairPlanPoint_2 = null;
		if (!stairSketchCurve_0.IsArc || stairSketchCurve_0.ArcCenter == null)
		{
			return false;
		}
		StairPlanPoint stairPlanPoint = hU5cYE0AcKb(stairPlanPoint_0, stairPlanPoint_1);
		double num = Distance(stairSketchCurve_0.ArcCenter, stairSketchCurve_0.Start);
		double num2 = stairPlanPoint_0.X - stairSketchCurve_0.ArcCenter.X;
		double num3 = stairPlanPoint_0.Y - stairSketchCurve_0.ArcCenter.Y;
		double num4 = 2.0 * (stairPlanPoint.X * num2 + stairPlanPoint.Y * num3);
		double num5 = num2 * num2 + num3 * num3 - num * num;
		double num6 = num4 * num4 - 4.0 * num5;
		if (num6 >= -1E-09)
		{
			num6 = Math.Max(0.0, num6);
			double num7 = Math.Sqrt(num6);
			foreach (double item in new double[2]
			{
				(0.0 - num4 - num7) / 2.0,
				(0.0 - num4 + num7) / 2.0
			}.OrderBy((double value) => Math.Abs(value)))
			{
				StairPlanPoint stairPlanPoint2 = new StairPlanPoint(stairPlanPoint_0.X + stairPlanPoint.X * item, stairPlanPoint_0.Y + stairPlanPoint.Y * item);
				if (EVvcdnPmFEu(stairPlanPoint2, stairSketchCurve_0))
				{
					stairPlanPoint_2 = stairPlanPoint2;
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private static StairPlanPoint hU5cYE0AcKb(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
	{
		double num = Distance(stairPlanPoint_0, stairPlanPoint_1);
		if (num <= 0.5)
		{
			throw new InvalidOperationException("Đường biên tại góc rẻ quạt quá ngắn.");
		}
		return new StairPlanPoint((stairPlanPoint_1.X - stairPlanPoint_0.X) / num, (stairPlanPoint_1.Y - stairPlanPoint_0.Y) / num);
	}

	private static StairPlanPoint QVgcY4SsgGs(StairSketchCurve stairSketchCurve_0)
	{
		return new StairPlanPoint((stairSketchCurve_0.Start.X + stairSketchCurve_0.End.X) / 2.0, (stairSketchCurve_0.Start.Y + stairSketchCurve_0.End.Y) / 2.0);
	}

	private static void ehQcYoB9cTA(StairSketchData stairSketchData_0, IEnumerable<int> ienumerable_0, IReadOnlyList<StairPlanPoint> ireadOnlyList_0, double double_0)
	{
		List<StairPlanPoint> list = stairSketchData_0.Risers.Select(QVgcY4SsgGs).ToList();
		List<(int, int)> list2 = xgvcYkeQTEm(ienumerable_0, stairSketchData_0.Risers.Count - 1);
		if (list2.Count == ireadOnlyList_0.Count)
		{
			if (double_0 > 0.5)
			{
				for (int i = 0; i < list2.Count; i++)
				{
					(int, int) tuple = list2[i];
					int item = tuple.Item1;
					int item2 = tuple.Item2;
					StairPlanPoint stairPlanPoint = ireadOnlyList_0[i];
					int num = item2 + 1;
					for (int j = item + 1; j < num; j++)
					{
						StairSketchCurve stairSketchCurve = stairSketchData_0.Risers[j];
						StairPlanPoint stairPlanPoint_ = ((Distance(stairPlanPoint, stairSketchCurve.Start) < Distance(stairPlanPoint, stairSketchCurve.End)) ? stairSketchCurve.End : stairSketchCurve.Start);
						StairPlanPoint stairPlanPoint2 = hU5cYE0AcKb(stairPlanPoint, stairPlanPoint_);
						list[j] = new StairPlanPoint(stairPlanPoint.X + stairPlanPoint2.X * double_0, stairPlanPoint.Y + stairPlanPoint2.Y * double_0);
					}
				}
				int num2 = 0;
				int num3 = 0;
				while (num2 < list.Count - 1)
				{
					if (num3 >= list2.Count || list2[num3].Item1 != num2)
					{
						SavcYpmGuFH(stairSketchData_0.Paths, list[num2], list[num2 + 1], "Đường dẫn thang rẻ quạt có đoạn trùng nhau hoặc bằng 0.");
						num2++;
						continue;
					}
					(int, int) tuple2 = list2[num3];
					int item3 = tuple2.Item1;
					int num4 = tuple2.Item2 + 1;
					int num5 = item3 + Math.Max(1, (num4 - item3) / 2);
					if (num5 < num4)
					{
						StairSketchCurve stairSketchCurve2 = B2ycdUk7xrL(list[item3], list[num4]);
						stairSketchCurve2.IsArc = true;
						stairSketchCurve2.ArcPoint = Copy(list[num5]);
						stairSketchCurve2.ArcCenter = DYIcYA7dP8w(stairSketchCurve2.Start, stairSketchCurve2.ArcPoint, stairSketchCurve2.End);
						stairSketchData_0.Paths.Add(stairSketchCurve2);
					}
					else
					{
						SavcYpmGuFH(stairSketchData_0.Paths, list[item3], list[num4], "Đường dẫn thang rẻ quạt có đoạn trùng nhau hoặc bằng 0.");
					}
					num2 = num4;
					num3++;
				}
				return;
			}
			throw new InvalidOperationException("Bán kính đường dẫn thang rẻ quạt không hợp lệ.");
		}
		throw new InvalidOperationException("Không ghép được tâm và cụm cổ bậc rẻ quạt để tạo đường dẫn.");
	}

	private static List<(int, int)> xgvcYkeQTEm(IEnumerable<int> ienumerable_0, int int_0)
	{
		List<int> list = (from index in (ienumerable_0 ?? Enumerable.Empty<int>()).Where((int index) => index >= 0 && index < int_0).Distinct()
			orderby index
			select index).ToList();
		List<(int, int)> list2 = new List<(int, int)>();
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list[num];
			int num3 = num2;
			while (num + 1 < list.Count && list[num + 1] == num3 + 1)
			{
				num++;
				num3 = list[num];
			}
			list2.Add((num2, num3));
		}
		return list2;
	}

	private static StairPlanPoint DYIcYA7dP8w(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, StairPlanPoint stairPlanPoint_2)
	{
		double num = 2.0 * (stairPlanPoint_0.X * (stairPlanPoint_1.Y - stairPlanPoint_2.Y) + stairPlanPoint_1.X * (stairPlanPoint_2.Y - stairPlanPoint_0.Y) + stairPlanPoint_2.X * (stairPlanPoint_0.Y - stairPlanPoint_1.Y));
		if (Math.Abs(num) <= 1E-09)
		{
			throw new InvalidOperationException("Ba điểm đường dẫn tại góc rẻ quạt đang thẳng hàng.");
		}
		double num2 = stairPlanPoint_0.X * stairPlanPoint_0.X + stairPlanPoint_0.Y * stairPlanPoint_0.Y;
		double num3 = stairPlanPoint_1.X * stairPlanPoint_1.X + stairPlanPoint_1.Y * stairPlanPoint_1.Y;
		double num4 = stairPlanPoint_2.X * stairPlanPoint_2.X + stairPlanPoint_2.Y * stairPlanPoint_2.Y;
		return new StairPlanPoint((num2 * (stairPlanPoint_1.Y - stairPlanPoint_2.Y) + num3 * (stairPlanPoint_2.Y - stairPlanPoint_0.Y) + num4 * (stairPlanPoint_0.Y - stairPlanPoint_1.Y)) / num, (num2 * (stairPlanPoint_2.X - stairPlanPoint_1.X) + num3 * (stairPlanPoint_0.X - stairPlanPoint_2.X) + num4 * (stairPlanPoint_1.X - stairPlanPoint_0.X)) / num);
	}

	private static void lBUcYF27JYD(IList<StairSketchCurve> ilist_0)
	{
		int num = 0;
		while (num < ilist_0.Count - 1)
		{
			StairSketchCurve stairSketchCurve = ilist_0[num];
			StairSketchCurve stairSketchCurve2 = ilist_0[num + 1];
			if (stairSketchCurve.IsArc || stairSketchCurve2.IsArc || !tGycdLpsDqa(stairSketchCurve.End, stairSketchCurve2.Start) || !cgUcYYGYq7q(stairSketchCurve, stairSketchCurve2))
			{
				num++;
				continue;
			}
			stairSketchCurve.End = Copy(stairSketchCurve2.End);
			ilist_0.RemoveAt(num + 1);
		}
	}

	private static bool cgUcYYGYq7q(StairSketchCurve stairSketchCurve_0, StairSketchCurve stairSketchCurve_1)
	{
		double num = stairSketchCurve_0.End.X - stairSketchCurve_0.Start.X;
		double num2 = stairSketchCurve_0.End.Y - stairSketchCurve_0.Start.Y;
		double num3 = stairSketchCurve_1.End.X - stairSketchCurve_1.Start.X;
		double num4 = stairSketchCurve_1.End.Y - stairSketchCurve_1.Start.Y;
		double num5 = Math.Sqrt(num * num + num2 * num2);
		double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (!(num5 > 0.5) || !(num6 > 0.5))
		{
			return false;
		}
		double num7 = Math.Abs(Cross(num, num2, num3, num4)) / (num5 * num6);
		double num8 = num * num3 + num2 * num4;
		if (!(num7 <= 1E-08))
		{
			return false;
		}
		return num8 > 0.0;
	}

	private static double Cross(double firstX, double firstY, double secondX, double secondY)
	{
		return firstX * secondY - firstY * secondX;
	}

	private static Dictionary<K3k4w6hxWQ61rwJGlN83, int> dHlcYdFYpU7(IEnumerable<StairSketchCurve> ienumerable_0)
	{
		Dictionary<K3k4w6hxWQ61rwJGlN83, int> dictionary = new Dictionary<K3k4w6hxWQ61rwJGlN83, int>();
		foreach (StairSketchCurve item in ienumerable_0)
		{
			Increment(dictionary, new K3k4w6hxWQ61rwJGlN83(item.Start));
			Increment(dictionary, new K3k4w6hxWQ61rwJGlN83(item.End));
		}
		return dictionary;
	}

	private static void Increment(Dictionary<K3k4w6hxWQ61rwJGlN83, int> values, K3k4w6hxWQ61rwJGlN83 key)
	{
		values[key] = ((!values.TryGetValue(key, out var value)) ? 1 : (value + 1));
	}

	private static void SavcYpmGuFH(ICollection<StairSketchCurve> icollection_0, StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1, string string_0)
	{
		if (!(Distance(stairPlanPoint_0, stairPlanPoint_1) > 0.5) || icollection_0.Any((StairSketchCurve item) => new i8enK1hxuFPtEb5J91r6(item.Start, item.End).Equals(new i8enK1hxuFPtEb5J91r6(stairPlanPoint_0, stairPlanPoint_1))))
		{
			throw new InvalidOperationException(string_0);
		}
		icollection_0.Add(B2ycdUk7xrL(stairPlanPoint_0, stairPlanPoint_1));
	}

	private static void Validate(object source, StairSketchData sketch, IReadOnlyList<List<StairSketchCurve>> boundaryChains, int expectedRisers)
	{
		if (sketch.Risers.Count != expectedRisers || sketch.Paths.Count < 1)
		{
			throw new InvalidOperationException("Sketch rẻ quạt không khớp tổng số cổ bậc.");
		}
		foreach (StairSketchCurve riser in sketch.Risers)
		{
			bool flag = EA2cYt6ggpy(riser, boundaryChains[0]);
			bool flag2 = EA2cYt6ggpy(riser, boundaryChains[1]);
			if (!flag || !flag2)
			{
				throw new InvalidOperationException("Có cổ bậc rẻ quạt chưa chạm đủ hai đường biên của vế thang.");
			}
		}
		int qPLhmL4Ukt2 = 0;
		while (true)
		{
			if (qPLhmL4Ukt2 < expectedRisers)
			{
				if (!sketch.Paths.Any((StairSketchCurve path) => RgxcdHcvXxM(sketch.Risers[qPLhmL4Ukt2], path)))
				{
					break;
				}
				qPLhmL4Ukt2++;
				continue;
			}
			return;
		}
		throw new InvalidOperationException("Đường dẫn chưa đi qua toàn bộ cổ bậc rẻ quạt.");
	}

	private static bool EA2cYt6ggpy(StairSketchCurve stairSketchCurve_0, IEnumerable<StairSketchCurve> ienumerable_0)
	{
		return ienumerable_0.Any((StairSketchCurve boundary) => qsIcYzObGOj(stairSketchCurve_0, boundary));
	}

	private static bool qsIcYzObGOj(StairSketchCurve stairSketchCurve_0, StairSketchCurve stairSketchCurve_1)
	{
		if (!stairSketchCurve_1.IsArc)
		{
			return RgxcdHcvXxM(stairSketchCurve_0, stairSketchCurve_1);
		}
		if (EVvcdnPmFEu(stairSketchCurve_0.Start, stairSketchCurve_1) || EVvcdnPmFEu(stairSketchCurve_0.End, stairSketchCurve_1))
		{
			return true;
		}
		double num = stairSketchCurve_0.End.X - stairSketchCurve_0.Start.X;
		double num2 = stairSketchCurve_0.End.Y - stairSketchCurve_0.Start.Y;
		double num3 = num * num + num2 * num2;
		if (num3 <= 1E-09 || stairSketchCurve_1.ArcCenter == null)
		{
			return false;
		}
		double num4 = stairSketchCurve_0.Start.X - stairSketchCurve_1.ArcCenter.X;
		double num5 = stairSketchCurve_0.Start.Y - stairSketchCurve_1.ArcCenter.Y;
		double num6 = 2.0 * (num * num4 + num2 * num5);
		double num7 = Distance(stairSketchCurve_1.ArcCenter, stairSketchCurve_1.Start);
		double num8 = num4 * num4 + num5 * num5 - num7 * num7;
		double num9 = num6 * num6 - 4.0 * num3 * num8;
		if (!(num9 < -1E-09))
		{
			double num10 = Math.Sqrt(Math.Max(0.0, num9));
			double[] array = new double[2]
			{
				(0.0 - num6 - num10) / (2.0 * num3),
				(0.0 - num6 + num10) / (2.0 * num3)
			};
			foreach (double num11 in array)
			{
				if (num11 >= -1E-09 && !(num11 > 1.000000001) && EVvcdnPmFEu(new StairPlanPoint(stairSketchCurve_0.Start.X + num * num11, stairSketchCurve_0.Start.Y + num2 * num11), stairSketchCurve_1))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private static bool ehBcdVP7q4w(StairPlanPoint stairPlanPoint_0, StairSketchCurve stairSketchCurve_0)
	{
		if (!stairSketchCurve_0.IsArc)
		{
			double num = Distance(stairSketchCurve_0.Start, stairSketchCurve_0.End);
			if (num > 0.5)
			{
				if (Math.Abs((stairSketchCurve_0.End.X - stairSketchCurve_0.Start.X) * (stairPlanPoint_0.Y - stairSketchCurve_0.Start.Y) - (stairSketchCurve_0.End.Y - stairSketchCurve_0.Start.Y) * (stairPlanPoint_0.X - stairSketchCurve_0.Start.X)) / num <= 0.5)
				{
					return (stairPlanPoint_0.X - stairSketchCurve_0.Start.X) * (stairPlanPoint_0.X - stairSketchCurve_0.End.X) + (stairPlanPoint_0.Y - stairSketchCurve_0.Start.Y) * (stairPlanPoint_0.Y - stairSketchCurve_0.End.Y) <= 0.25;
				}
				return false;
			}
			return false;
		}
		return EVvcdnPmFEu(stairPlanPoint_0, stairSketchCurve_0);
	}

	private static bool EVvcdnPmFEu(StairPlanPoint stairPlanPoint_0, StairSketchCurve stairSketchCurve_0)
	{
		if (stairSketchCurve_0.IsArc && stairSketchCurve_0.ArcCenter != null && stairSketchCurve_0.ArcPoint != null)
		{
			double num = Distance(stairSketchCurve_0.ArcCenter, stairSketchCurve_0.Start);
			if (Math.Abs(Distance(stairSketchCurve_0.ArcCenter, stairPlanPoint_0) - num) <= 0.5)
			{
				double num2 = Math.Atan2(stairSketchCurve_0.Start.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.Start.X - stairSketchCurve_0.ArcCenter.X);
				double num3 = Math.Atan2(stairSketchCurve_0.ArcPoint.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.ArcPoint.X - stairSketchCurve_0.ArcCenter.X);
				double num4 = Math.Atan2(stairSketchCurve_0.End.Y - stairSketchCurve_0.ArcCenter.Y, stairSketchCurve_0.End.X - stairSketchCurve_0.ArcCenter.X);
				double num5 = Math.Atan2(stairPlanPoint_0.Y - stairSketchCurve_0.ArcCenter.Y, stairPlanPoint_0.X - stairSketchCurve_0.ArcCenter.X);
				if (udJcdsTxFis(num3 - num2) <= udJcdsTxFis(num4 - num2) + 1E-09)
				{
					return udJcdsTxFis(num5 - num2) <= udJcdsTxFis(num4 - num2) + 1E-06;
				}
				return udJcdsTxFis(num2 - num5) <= udJcdsTxFis(num2 - num4) + 1E-06;
			}
			return false;
		}
		return false;
	}

	private static double udJcdsTxFis(double double_0)
	{
		double num = Math.PI * 2.0;
		double_0 %= num;
		if (!(double_0 >= 0.0))
		{
			return double_0 + num;
		}
		return double_0;
	}

	private static bool RgxcdHcvXxM(StairSketchCurve stairSketchCurve_0, StairSketchCurve stairSketchCurve_1)
	{
		if (ehBcdVP7q4w(stairSketchCurve_0.Start, stairSketchCurve_1) || ehBcdVP7q4w(stairSketchCurve_0.End, stairSketchCurve_1) || ehBcdVP7q4w(stairSketchCurve_1.Start, stairSketchCurve_0) || ehBcdVP7q4w(stairSketchCurve_1.End, stairSketchCurve_0))
		{
			return true;
		}
		double num = Orientation(stairSketchCurve_0.Start, stairSketchCurve_0.End, stairSketchCurve_1.Start);
		double num2 = Orientation(stairSketchCurve_0.Start, stairSketchCurve_0.End, stairSketchCurve_1.End);
		double num3 = Orientation(stairSketchCurve_1.Start, stairSketchCurve_1.End, stairSketchCurve_0.Start);
		double num4 = Orientation(stairSketchCurve_1.Start, stairSketchCurve_1.End, stairSketchCurve_0.End);
		if (num * num2 < 0.0)
		{
			return num3 * num4 < 0.0;
		}
		return false;
	}

	private static double Orientation(StairPlanPoint start, StairPlanPoint end, StairPlanPoint point)
	{
		return (end.X - start.X) * (point.Y - start.Y) - (end.Y - start.Y) * (point.X - start.X);
	}

	private static StairSketchCurve B2ycdUk7xrL(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
	{
		return new StairSketchCurve
		{
			Start = Copy(stairPlanPoint_0),
			End = Copy(stairPlanPoint_1)
		};
	}

	private static StairPlanPoint Copy(StairPlanPoint point)
	{
		return new StairPlanPoint(point.X, point.Y);
	}

	private static bool tGycdLpsDqa(StairPlanPoint stairPlanPoint_0, StairPlanPoint stairPlanPoint_1)
	{
		return new K3k4w6hxWQ61rwJGlN83(stairPlanPoint_0).Equals(new K3k4w6hxWQ61rwJGlN83(stairPlanPoint_1));
	}

	private static double Distance(StairPlanPoint first, StairPlanPoint second)
	{
		double num = second.X - first.X;
		double num2 = second.Y - first.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	internal static bool BNCLNVrLCLFmo0beqJVS()
	{
		return qjcpTVrLLVeX2OgwSa5T == null;
	}
}
