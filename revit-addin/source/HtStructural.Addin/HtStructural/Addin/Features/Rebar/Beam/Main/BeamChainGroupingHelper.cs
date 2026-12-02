using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public static class BeamChainGroupingHelper
{
	public class TXPEIX3UQL4cYVHfYAUw
	{
		[CompilerGenerated]
		private FamilyInstance JJh3U6DO9tU;

		[CompilerGenerated]
		private Curve pXj3UrZOyqQ;

		[CompilerGenerated]
		private double Qqv3UXTjXWC;

		[CompilerGenerated]
		private double mGB3U0Nl76k;

		[CompilerGenerated]
		private string N0j3U20x8Zi;

		[CompilerGenerated]
		private double jxh3UfBQE6o;

		[CompilerGenerated]
		private double p7Y3UI9aXIk;

		internal static object WofrBYruu1iDUX8QerZ5;

		public FamilyInstance Beam
		{
			[CompilerGenerated]
			get
			{
				return JJh3U6DO9tU;
			}
			[CompilerGenerated]
			set
			{
				JJh3U6DO9tU = value;
			}
		}

		public Curve OrientedCurve
		{
			[CompilerGenerated]
			get
			{
				return pXj3UrZOyqQ;
			}
			[CompilerGenerated]
			set
			{
				pXj3UrZOyqQ = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return Qqv3UXTjXWC;
			}
			[CompilerGenerated]
			set
			{
				Qqv3UXTjXWC = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return mGB3U0Nl76k;
			}
			[CompilerGenerated]
			set
			{
				mGB3U0Nl76k = value;
			}
		}

		public string Mark
		{
			[CompilerGenerated]
			get
			{
				return N0j3U20x8Zi;
			}
			[CompilerGenerated]
			set
			{
				N0j3U20x8Zi = value;
			}
		}

		public double StartStationFt
		{
			[CompilerGenerated]
			get
			{
				return jxh3UfBQE6o;
			}
			[CompilerGenerated]
			set
			{
				jxh3UfBQE6o = value;
			}
		}

		public double EndStationFt
		{
			[CompilerGenerated]
			get
			{
				return p7Y3UI9aXIk;
			}
			[CompilerGenerated]
			set
			{
				p7Y3UI9aXIk = value;
			}
		}

		public double LengthFt => EndStationFt - StartStationFt;

		internal static bool NagPd5ru1JHuwVyFYsxS()
		{
			return WofrBYruu1iDUX8QerZ5 == null;
		}
	}

	private class qBu1c73Uy2Mxx41gltmh
	{
		[CompilerGenerated]
		private double oNS3USQoKan;

		[CompilerGenerated]
		private double Gyk3UWk5hlY;

		[CompilerGenerated]
		private double viC3U8Ys2do;

		[CompilerGenerated]
		private double Ufa3U5fhKrX;

		[CompilerGenerated]
		private double Vq93Uu4nB8B;

		[CompilerGenerated]
		private BeamDetailSupportType qEn3U12cqxQ;

		[CompilerGenerated]
		private Element UTt3U7NA2Zc;

		internal static object LrxV8ZruOL5Ys1QvUMw4;

		public double StationFt
		{
			[CompilerGenerated]
			get
			{
				return oNS3USQoKan;
			}
			[CompilerGenerated]
			set
			{
				oNS3USQoKan = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return Gyk3UWk5hlY;
			}
			[CompilerGenerated]
			set
			{
				Gyk3UWk5hlY = value;
			}
		}

		public double SectionWidthMm
		{
			[CompilerGenerated]
			get
			{
				return viC3U8Ys2do;
			}
			[CompilerGenerated]
			set
			{
				viC3U8Ys2do = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return Ufa3U5fhKrX;
			}
			[CompilerGenerated]
			set
			{
				Ufa3U5fhKrX = value;
			}
		}

		public double SectionHeightMm
		{
			[CompilerGenerated]
			get
			{
				return Vq93Uu4nB8B;
			}
			[CompilerGenerated]
			set
			{
				Vq93Uu4nB8B = value;
			}
		}

		public BeamDetailSupportType SupportType
		{
			[CompilerGenerated]
			get
			{
				return qEn3U12cqxQ;
			}
			[CompilerGenerated]
			set
			{
				qEn3U12cqxQ = value;
			}
		}

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return UTt3U7NA2Zc;
			}
			[CompilerGenerated]
			set
			{
				UTt3U7NA2Zc = value;
			}
		}

		internal static bool kLk5kfruqrhUi7glSgpE()
		{
			return LrxV8ZruOL5Ys1QvUMw4 == null;
		}
	}

	private static object DEfnoswHb2DCNKsUGJYA;

	public static List<FamilyInstance> caBsUc2UoZu(Document document_0, IEnumerable<ElementId> ienumerable_0)
	{
		List<FamilyInstance> list = new List<FamilyInstance>();
		if (document_0 == null || ienumerable_0 == null)
		{
			return list;
		}
		HashSet<long> hashSet = new HashSet<long>();
		Queue<ElementId> queue = new Queue<ElementId>(ienumerable_0.Where((ElementId id) => id != null && id != ElementId.InvalidElementId));
		while (queue.Count > 0)
		{
			ElementId elementId = queue.Dequeue();
			long item = elementId.bqynAg4Pog4();
			if (!hashSet.Add(item))
			{
				continue;
			}
			Element element = document_0.GetElement(elementId);
			if (element == null)
			{
				continue;
			}
			if (!(element is Group obj))
			{
				if (element is FamilyInstance { Category: not null } familyInstance && familyInstance.Category.Id.bqynAg4Pog4() == -2001320 && !BeamDetailingCommand.T3VUZbbsgom(familyInstance))
				{
					list.Add(familyInstance);
				}
				continue;
			}
			IList<ElementId> memberIds = obj.GetMemberIds();
			if (memberIds == null)
			{
				continue;
			}
			foreach (ElementId item2 in memberIds)
			{
				if (item2 != null && item2 != ElementId.InvalidElementId)
				{
					queue.Enqueue(item2);
				}
			}
		}
		return list;
	}

	public static bool QZgsUTN6u1X(object object_1)
	{
		if (object_1 is FamilyInstance familyInstance)
		{
			if (!(familyInstance.Location is LocationCurve locationCurve) || locationCurve.Curve == null)
			{
				return false;
			}
			return !(locationCurve.Curve is Line);
		}
		return false;
	}

	public static bool mQWsU3KINrn(XYZ xyz_0, XYZ xyz_1, object object_1, out XYZ xyz_2, out XYZ xyz_3, out double double_0)
	{
		xyz_2 = XYZ.Zero;
		xyz_3 = XYZ.BasisX;
		double_0 = double.MaxValue;
		if (!((GeometryObject)object_1 == null))
		{
			XYZ xYZ = xyz_1 - xyz_0;
			double length = xYZ.GetLength();
			if (length >= 1E-06)
			{
				XYZ xYZ2 = xYZ / length;
				IList<XYZ> list = ((Curve)object_1).Tessellate();
				if (list == null || list.Count < 2)
				{
					list = new List<XYZ>
					{
						((Curve)object_1).GetEndPoint(0),
						((Curve)object_1).GetEndPoint(1)
					};
				}
				double num = double.MaxValue;
				XYZ xYZ3 = XYZ.Zero;
				XYZ xYZ4 = XYZ.BasisX;
				double num2 = 0.85;
				for (int i = 0; i < list.Count - 1; i++)
				{
					XYZ xYZ5 = new XYZ(list[i].X, list[i].Y, 0.0);
					XYZ xYZ6 = new XYZ(list[i + 1].X, list[i + 1].Y, 0.0);
					XYZ xYZ7 = xYZ6 - xYZ5;
					double length2 = xYZ7.GetLength();
					if (length2 >= 1E-06)
					{
						XYZ xYZ8 = xYZ7 / length2;
						c6psUZaYJ2Z(xyz_0 - xYZ2 * num2, xyz_1 + xYZ2 * num2, xYZ5, xYZ6, out var _, out var xyz_5, out var double_1);
						if (double_1 < num)
						{
							num = double_1;
							xYZ3 = xyz_5;
							xYZ4 = xYZ8;
						}
					}
				}
				double_0 = num;
				xyz_2 = xYZ3;
				xyz_3 = xYZ4;
				if (object_1 is Arc arc)
				{
					XYZ xYZ9 = new XYZ(arc.Center.X, arc.Center.Y, 0.0);
					XYZ xYZ10 = xyz_2 - xYZ9;
					if (!xYZ10.IsZeroLength())
					{
						XYZ xYZ11 = xYZ10.Normalize();
						XYZ xYZ12 = new XYZ(0.0 - xYZ11.Y, xYZ11.X, 0.0);
						if (xYZ12.DotProduct(xYZ4) < 0.0)
						{
							xYZ12 = -xYZ12;
						}
						xyz_3 = xYZ12;
					}
				}
				return num <= 0.85;
			}
			return false;
		}
		return false;
	}

	private static void c6psUZaYJ2Z(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out XYZ xyz_4, out XYZ xyz_5, out double double_0)
	{
		XYZ xYZ = xyz_1 - xyz_0;
		XYZ xYZ2 = xyz_3 - xyz_2;
		XYZ source = xyz_0 - xyz_2;
		double num = xYZ.DotProduct(xYZ);
		double num2 = xYZ2.DotProduct(xYZ2);
		double num3 = xYZ2.DotProduct(source);
		if (num > 1E-09 || !(num2 <= 1E-09))
		{
			double num7;
			double num8;
			if (num > 1E-09)
			{
				double num4 = xYZ.DotProduct(source);
				if (num2 > 1E-09)
				{
					double num5 = xYZ.DotProduct(xYZ2);
					double num6 = num * num2 - num5 * num5;
					num7 = ((!(Math.Abs(num6) <= 1E-09)) ? Math.Max(0.0, Math.Min(1.0, (num5 * num3 - num4 * num2) / num6)) : 0.0);
					num8 = (num5 * num7 + num3) / num2;
					if (num8 >= 0.0)
					{
						if (!(num8 <= 1.0))
						{
							num8 = 1.0;
							num7 = Math.Max(0.0, Math.Min(1.0, (num5 - num4) / num));
						}
					}
					else
					{
						num8 = 0.0;
						num7 = Math.Max(0.0, Math.Min(1.0, (0.0 - num4) / num));
					}
				}
				else
				{
					num8 = 0.0;
					num7 = Math.Max(0.0, Math.Min(1.0, (0.0 - num4) / num));
				}
			}
			else
			{
				num7 = 0.0;
				num8 = Math.Max(0.0, Math.Min(1.0, num3 / num2));
			}
			xyz_4 = xyz_0 + xYZ * num7;
			xyz_5 = xyz_2 + xYZ2 * num8;
			double_0 = xyz_4.DistanceTo(xyz_5);
		}
		else
		{
			xyz_4 = xyz_0;
			xyz_5 = xyz_2;
			double_0 = xyz_4.DistanceTo(xyz_5);
		}
	}

	public static List<Curve> VsusUPpvijX(object object_1, double double_0 = 0.00328)
	{
		List<Curve> list = new List<Curve>();
		if (!((GeometryObject)object_1 == null))
		{
			if (object_1 is Arc || object_1 is Line)
			{
				list.Add((Curve)object_1);
				return list;
			}
			double endParameter = ((Curve)object_1).GetEndParameter(0);
			double endParameter2 = ((Curve)object_1).GetEndParameter(1);
			TuOsURwoRt1((Curve)object_1, endParameter, endParameter2, double_0, 0, list);
			return list;
		}
		return list;
	}

	private static void TuOsURwoRt1(Curve curve_0, double double_0, double double_1, double double_2, int int_0, List<Curve> list_0)
	{
		XYZ xYZ = curve_0.Evaluate(double_0, normalized: false);
		XYZ xYZ2 = curve_0.Evaluate(double_1, normalized: false);
		double num = xYZ.DistanceTo(xYZ2);
		if (!(num >= 0.01))
		{
			return;
		}
		double num2 = 0.5 * (double_0 + double_1);
		XYZ xYZ3 = curve_0.Evaluate(num2, normalized: false);
		Curve curve = null;
		try
		{
			XYZ xYZ4 = (xYZ3 - xYZ).Normalize();
			XYZ source = (xYZ2 - xYZ3).Normalize();
			curve = ((!(xYZ4.CrossProduct(source).GetLength() >= 0.0001)) ? ((Curve)Line.CreateBound(xYZ, xYZ2)) : ((Curve)Arc.Create(xYZ, xYZ2, xYZ3)));
		}
		catch
		{
			curve = Line.CreateBound(xYZ, xYZ2);
		}
		if (int_0 < 6 && curve != null)
		{
			XYZ point = curve_0.Evaluate(0.25 * (3.0 * double_0 + double_1), normalized: false);
			XYZ point2 = curve_0.Evaluate(0.25 * (double_0 + 3.0 * double_1), normalized: false);
			double val = curve.Project(point)?.Distance ?? 0.0;
			double val2 = curve.Project(point2)?.Distance ?? 0.0;
			if (Math.Max(val, val2) > double_2 && num > 0.5)
			{
				TuOsURwoRt1(curve_0, double_0, num2, double_2, int_0 + 1, list_0);
				TuOsURwoRt1(curve_0, num2, double_1, double_2, int_0 + 1, list_0);
				return;
			}
		}
		if (curve != null)
		{
			list_0.Add(curve);
		}
	}

	public static List<List<TXPEIX3UQL4cYVHfYAUw>> x98sUJhKUlw(object object_1, List<FamilyInstance> list_0, Func<Element, double> func_0, Func<Element, double> func_1)
	{
		List<List<TXPEIX3UQL4cYVHfYAUw>> list = new List<List<TXPEIX3UQL4cYVHfYAUw>>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		List<FamilyInstance> l2X3Lia4Qsb = new List<FamilyInstance>();
		foreach (FamilyInstance item in list_0)
		{
			if (QZgsUTN6u1X(item))
			{
				l2X3Lia4Qsb.Add(item);
			}
		}
		if (l2X3Lia4Qsb.Count != 0)
		{
			int count = l2X3Lia4Qsb.Count;
			double[] jmI3LlTKDT7 = new double[count];
			double[] Tdd3LMRqOmA = new double[count];
			Curve[] lSR3LeQ8KVB = new Curve[count];
			for (int i = 0; i < count; i++)
			{
				jmI3LlTKDT7[i] = func_0(l2X3Lia4Qsb[i]);
				Tdd3LMRqOmA[i] = func_1(l2X3Lia4Qsb[i]);
				lSR3LeQ8KVB[i] = (l2X3Lia4Qsb[i].Location as LocationCurve)?.Curve;
			}
			bool[] array = new bool[count];
			for (int j = 0; j < count; j++)
			{
				if (array[j] || lSR3LeQ8KVB[j] == null)
				{
					continue;
				}
				List<int> list2 = new List<int> { j };
				array[j] = true;
				bool flag = true;
				while (flag)
				{
					flag = false;
					for (int k = 0; k < count; k++)
					{
						if (array[k] || lSR3LeQ8KVB[k] == null || Math.Abs(jmI3LlTKDT7[k] - jmI3LlTKDT7[j]) > 10.0)
						{
							continue;
						}
						foreach (int item2 in list2)
						{
							if (eUlsUDcG46e(lSR3LeQ8KVB[item2], lSR3LeQ8KVB[k], 3.9370078740157477, 3.5))
							{
								list2.Add(k);
								array[k] = true;
								flag = true;
								break;
							}
						}
					}
				}
				List<TXPEIX3UQL4cYVHfYAUw> list3 = nMwsUBj4ZXP(list2.Select((int idx) => (l2X3Lia4Qsb[idx], lSR3LeQ8KVB[idx], jmI3LlTKDT7[idx], Tdd3LMRqOmA[idx])).ToList(), 3.9370078740157477);
				if (list3.Count > 0)
				{
					list.Add(list3);
				}
			}
			return list;
		}
		return list;
	}

	private static bool eUlsUDcG46e(Curve curve_0, Curve curve_1, double double_0, double double_1)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		XYZ endPoint3 = curve_1.GetEndPoint(0);
		XYZ endPoint4 = curve_1.GetEndPoint(1);
		if (Math.Abs(endPoint.Z - endPoint3.Z) <= double_1)
		{
			if (curve_0 is Arc arc && curve_1 is Arc arc2)
			{
				XYZ xYZ = new XYZ(arc.Center.X, arc.Center.Y, 0.0);
				XYZ source = new XYZ(arc2.Center.X, arc2.Center.Y, 0.0);
				if (!(xYZ.DistanceTo(source) >= 1.5))
				{
					if (!(Math.Abs(arc.Radius - arc2.Radius) >= 0.8))
					{
						return Math.Min(Math.Min(Fm8sUvHDslB(endPoint).DistanceTo(Fm8sUvHDslB(endPoint3)), Fm8sUvHDslB(endPoint).DistanceTo(Fm8sUvHDslB(endPoint4))), Math.Min(Fm8sUvHDslB(endPoint2).DistanceTo(Fm8sUvHDslB(endPoint3)), Fm8sUvHDslB(endPoint2).DistanceTo(Fm8sUvHDslB(endPoint4)))) <= double_0;
					}
					return false;
				}
			}
			(int, XYZ, int, XYZ)[] array = new (int, XYZ, int, XYZ)[4]
			{
				(1, endPoint2, 0, endPoint3),
				(0, endPoint, 1, endPoint4),
				(1, endPoint2, 1, endPoint4),
				(0, endPoint, 0, endPoint3)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(int, XYZ, int, XYZ) tuple = array[i];
				XYZ xYZ2 = Fm8sUvHDslB(tuple.Item2);
				XYZ xYZ3 = Fm8sUvHDslB(tuple.Item4);
				double num = xYZ2.DistanceTo(xYZ3);
				if (!(num > double_0))
				{
					XYZ xYZ4 = MCUsUbdSaVN(curve_0, tuple.Item1);
					XYZ source2 = MCUsUbdSaVN(curve_1, tuple.Item3);
					if (xYZ4.DotProduct(source2) <= -0.75 && (num <= 0.45 || !((xYZ3 - xYZ2).Normalize().DotProduct(xYZ4) < 0.8)))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private static XYZ MCUsUbdSaVN(Curve curve_0, int int_0)
	{
		double endParameter = curve_0.GetEndParameter(int_0);
		Transform transform = curve_0.ComputeDerivatives(endParameter, normalized: false);
		XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
		if (!xYZ.IsZeroLength())
		{
			xYZ = xYZ.Normalize();
		}
		if (int_0 == 0)
		{
			return -xYZ;
		}
		return xYZ;
	}

	private static XYZ Fm8sUvHDslB(XYZ xyz_0)
	{
		return new XYZ(xyz_0.X, xyz_0.Y, 0.0);
	}

	private static List<TXPEIX3UQL4cYVHfYAUw> nMwsUBj4ZXP(List<(FamilyInstance, Curve, double, double)> list_0, double double_0)
	{
		List<TXPEIX3UQL4cYVHfYAUw> list = new List<TXPEIX3UQL4cYVHfYAUw>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		if (list_0.Count != 1)
		{
			if (list_0.All(((FamilyInstance Beam, Curve RawCurve, double WidthMm, double HeightMm) x) => x.RawCurve is Arc))
			{
				List<Arc> source = list_0.Select(((FamilyInstance Beam, Curve RawCurve, double WidthMm, double HeightMm) x) => (Arc)x.RawCurve).ToList();
				XYZ PVU3Uqn1OXu = new XYZ(source.Average((Arc a) => a.Center.X), source.Average((Arc a) => a.Center.Y), 0.0);
				if (source.All((Arc a) => Fm8sUvHDslB(a.Center).DistanceTo(PVU3Uqn1OXu) < 1.5))
				{
					return zmhsUG6rfic(list_0, PVU3Uqn1OXu);
				}
			}
			int count = list_0.Count;
			bool[] array = new bool[count];
			int num = 0;
			bool flag = false;
			double num2 = double.MaxValue;
			for (int num3 = 0; num3 < count; num3++)
			{
				for (int num4 = 0; num4 <= 1; num4++)
				{
					XYZ xYZ = Fm8sUvHDslB(list_0[num3].Item2.GetEndPoint(num4));
					bool flag2 = false;
					for (int num5 = 0; num5 < count; num5++)
					{
						if (num3 != num5)
						{
							double val = xYZ.DistanceTo(Fm8sUvHDslB(list_0[num5].Item2.GetEndPoint(0)));
							double val2 = xYZ.DistanceTo(Fm8sUvHDslB(list_0[num5].Item2.GetEndPoint(1)));
							if (Math.Min(val, val2) <= double_0)
							{
								flag2 = true;
								break;
							}
						}
					}
					double num6 = ((!flag2) ? 0.0 : 1000000.0) + xYZ.X * 10.0 + xYZ.Y;
					if (!(num6 >= num2))
					{
						num2 = num6;
						num = num3;
						flag = num4 == 1;
					}
				}
			}
			int num7 = num;
			bool flag3 = flag;
			double num8 = 0.0;
			while (num7 >= 0 && !array[num7])
			{
				array[num7] = true;
				(FamilyInstance, Curve, double, double) tuple = list_0[num7];
				Curve curve = ((!flag3) ? tuple.Item2 : tuple.Item2.CreateReversed());
				if (list.Count > 0)
				{
					XYZ xYZ2 = Fm8sUvHDslB(list.Last().OrientedCurve.GetEndPoint(1));
					XYZ source2 = Fm8sUvHDslB(curve.GetEndPoint(0));
					double num9 = xYZ2.DistanceTo(source2);
					if (num9 > 0.01 && num9 <= double_0)
					{
						num8 += num9;
					}
				}
				double length = curve.Length;
				TXPEIX3UQL4cYVHfYAUw tXPEIX3UQL4cYVHfYAUw = new TXPEIX3UQL4cYVHfYAUw
				{
					Beam = tuple.Item1,
					OrientedCurve = curve,
					WidthMm = tuple.Item3,
					HeightMm = tuple.Item4
				};
				Parameter parameter = ((Element)tuple.Item1).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_038c;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_038c;
				IL_038c:
				tXPEIX3UQL4cYVHfYAUw.Mark = (string)obj;
				tXPEIX3UQL4cYVHfYAUw.StartStationFt = num8;
				tXPEIX3UQL4cYVHfYAUw.EndStationFt = num8 + length;
				list.Add(tXPEIX3UQL4cYVHfYAUw);
				num8 += length;
				XYZ xYZ3 = Fm8sUvHDslB(curve.GetEndPoint(1));
				int num10 = -1;
				bool flag4 = false;
				double num11 = double_0;
				for (int num12 = 0; num12 < count; num12++)
				{
					if (!array[num12])
					{
						double num13 = xYZ3.DistanceTo(Fm8sUvHDslB(list_0[num12].Item2.GetEndPoint(0)));
						double num14 = xYZ3.DistanceTo(Fm8sUvHDslB(list_0[num12].Item2.GetEndPoint(1)));
						if (!(num13 >= num11))
						{
							num11 = num13;
							num10 = num12;
							flag4 = false;
						}
						if (num14 < num11)
						{
							num11 = num14;
							num10 = num12;
							flag4 = true;
						}
					}
				}
				num7 = num10;
				flag3 = flag4;
			}
			return list;
		}
		(FamilyInstance, Curve, double, double) tuple2 = list_0[0];
		Curve curve2 = qn6sUh1U4qY(tuple2.Item2);
		TXPEIX3UQL4cYVHfYAUw tXPEIX3UQL4cYVHfYAUw2 = new TXPEIX3UQL4cYVHfYAUw
		{
			Beam = tuple2.Item1,
			OrientedCurve = curve2,
			WidthMm = tuple2.Item3,
			HeightMm = tuple2.Item4
		};
		Parameter parameter2 = ((Element)tuple2.Item1).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj2;
		if (parameter2 != null)
		{
			obj2 = parameter2.AsString();
			if (obj2 != null)
			{
				goto IL_0116;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_0116;
		IL_0116:
		tXPEIX3UQL4cYVHfYAUw2.Mark = (string)obj2;
		tXPEIX3UQL4cYVHfYAUw2.StartStationFt = 0.0;
		tXPEIX3UQL4cYVHfYAUw2.EndStationFt = curve2.Length;
		list.Add(tXPEIX3UQL4cYVHfYAUw2);
		return list;
	}

	private static List<TXPEIX3UQL4cYVHfYAUw> zmhsUG6rfic(List<(FamilyInstance, Curve, double, double)> list_0, XYZ xyz_0)
	{
		double num = list_0.Average(((FamilyInstance Beam, Curve RawCurve, double WidthMm, double HeightMm) x) => ((Arc)x.RawCurve).Radius);
		var list = list_0.Select(((FamilyInstance Beam, Curve RawCurve, double WidthMm, double HeightMm) item2) =>
		{
			XYZ xYZ4 = item2.RawCurve.Evaluate(0.5, normalized: true);
			double midAngle = Math.Atan2(xYZ4.Y - xyz_0.Y, xYZ4.X - xyz_0.X);
			return new
			{
				Item = item2,
				MidAngle = midAngle
			};
		}).OrderBy(x => x.MidAngle).ToList();
		int count = list.Count;
		int num2 = 0;
		double num3 = -1.0;
		for (int num4 = 0; num4 < count; num4++)
		{
			int num5 = (num4 + 1) % count;
			double num6 = list[num5].MidAngle - list[num4].MidAngle;
			if (num5 == 0)
			{
				num6 += Math.PI * 2.0;
			}
			if (!(num6 <= num3))
			{
				num3 = num6;
				num2 = num5;
			}
		}
		List<TXPEIX3UQL4cYVHfYAUw> list2 = new List<TXPEIX3UQL4cYVHfYAUw>();
		double num7 = 0.0;
		TXPEIX3UQL4cYVHfYAUw tXPEIX3UQL4cYVHfYAUw;
		object obj;
		double length;
		for (int num8 = 0; num8 < count; tXPEIX3UQL4cYVHfYAUw.Mark = (string)obj, tXPEIX3UQL4cYVHfYAUw.StartStationFt = num7, tXPEIX3UQL4cYVHfYAUw.EndStationFt = num7 + length, list2.Add(tXPEIX3UQL4cYVHfYAUw), num7 += length, num8++)
		{
			int index = (num2 + num8) % count;
			(FamilyInstance, Curve, double, double) item = list[index].Item;
			Curve curve = item.Item2;
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ xYZ = new XYZ(endPoint.X - xyz_0.X, endPoint.Y - xyz_0.Y, 0.0);
			XYZ xYZ2 = new XYZ(endPoint2.X - xyz_0.X, endPoint2.Y - xyz_0.Y, 0.0);
			if (!(xYZ.X * xYZ2.Y - xYZ.Y * xYZ2.X >= 0.0))
			{
				curve = curve.CreateReversed();
			}
			if (list2.Count > 0)
			{
				XYZ xYZ3 = Fm8sUvHDslB(list2.Last().OrientedCurve.GetEndPoint(1));
				XYZ source = Fm8sUvHDslB(curve.GetEndPoint(0));
				double num9 = xYZ3.DistanceTo(source);
				if (num9 > 0.005 && num9 < num)
				{
					double num10 = 2.0 * Math.Asin(Math.Min(1.0, num9 / (2.0 * num)));
					num7 += num * num10;
				}
			}
			length = curve.Length;
			tXPEIX3UQL4cYVHfYAUw = new TXPEIX3UQL4cYVHfYAUw
			{
				Beam = item.Item1,
				OrientedCurve = curve,
				WidthMm = item.Item3,
				HeightMm = item.Item4
			};
			Parameter parameter = ((Element)item.Item1).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					continue;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
		}
		return list2;
	}

	private static Curve qn6sUh1U4qY(object object_1)
	{
		if (!((GeometryObject)object_1 == null))
		{
			XYZ endPoint = ((Curve)object_1).GetEndPoint(0);
			XYZ endPoint2 = ((Curve)object_1).GetEndPoint(1);
			if (!(endPoint.X <= endPoint2.X + 0.01) || (!(Math.Abs(endPoint.X - endPoint2.X) > 0.01) && endPoint.Y > endPoint2.Y))
			{
				return ((Curve)object_1).CreateReversed();
			}
			return (Curve)object_1;
		}
		return null;
	}

	public static BeamGroupModel mWasUw7Fcpo(Document document_0, List<TXPEIX3UQL4cYVHfYAUw> list_0, bool bool_0, SupportScanOptions supportScanOptions_0, int int_0, Func<Element, double> func_0, Func<Element, double> func_1, Func<Element, string> func_2)
	{
		if (document_0 == null || list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		if (supportScanOptions_0 == null)
		{
			supportScanOptions_0 = SupportScanOptionsWindow.ScnsG0y4uj3();
		}
		HashSet<ElementId> cuw3U4jUDTg = new HashSet<ElementId>(list_0.Select((TXPEIX3UQL4cYVHfYAUw s) => s.Beam.Id));
		double endStationFt = list_0.Last().EndStationFt;
		if (endStationFt > 0.1)
		{
			bool flag = list_0.All((TXPEIX3UQL4cYVHfYAUw s) => s.OrientedCurve is Arc);
			double num = ((!flag) ? 0.0 : list_0.Average((TXPEIX3UQL4cYVHfYAUw s) => ((Arc)s.OrientedCurve).Radius));
			XYZ xYZ = ((!flag) ? XYZ.Zero : new XYZ(list_0.Average((TXPEIX3UQL4cYVHfYAUw s) => ((Arc)s.OrientedCurve).Center.X), list_0.Average((TXPEIX3UQL4cYVHfYAUw s) => ((Arc)s.OrientedCurve).Center.Y), list_0.Average((TXPEIX3UQL4cYVHfYAUw s) => ((Arc)s.OrientedCurve).Center.Z)));
			BoundingBoxXYZ boundingBoxXYZ = null;
			foreach (TXPEIX3UQL4cYVHfYAUw item2 in list_0)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item2.Beam).get_BoundingBox((View)null);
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
			List<Element> list = new List<Element>();
			if (boundingBoxXYZ != null)
			{
				double num2 = 1.5;
				double num3 = ((!supportScanOptions_0.IncludeFoundations) ? 1.5 : 2.0);
				double num4 = 2.0;
				Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - num2, boundingBoxXYZ.Min.Y - num2, boundingBoxXYZ.Min.Z - num3), new XYZ(boundingBoxXYZ.Max.X + num2, boundingBoxXYZ.Max.Y + num2, boundingBoxXYZ.Max.Z + num4));
				List<BuiltInCategory> list2 = new List<BuiltInCategory>();
				if (supportScanOptions_0.IncludeColumns)
				{
					list2.Add(BuiltInCategory.OST_StructuralColumns);
					list2.Add(BuiltInCategory.OST_Columns);
				}
				if (supportScanOptions_0.IncludeWalls)
				{
					list2.Add(BuiltInCategory.OST_Walls);
				}
				if (supportScanOptions_0.IncludeBeams)
				{
					list2.Add(BuiltInCategory.OST_StructuralFraming);
				}
				if (supportScanOptions_0.IncludeFoundations)
				{
					list2.Add(BuiltInCategory.OST_StructuralFoundation);
				}
				if (list2.Count > 0)
				{
					ElementMulticategoryFilter filter = new ElementMulticategoryFilter(list2);
					List<Element> list3 = (from x in new FilteredElementCollector(document_0).WherePasses(new BoundingBoxIntersectsFilter(outline)).WherePasses(filter).WhereElementIsNotElementType()
						where !cuw3U4jUDTg.Contains(x.Id)
						select x).ToList();
					double z = boundingBoxXYZ.Min.Z;
					double z2 = boundingBoxXYZ.Max.Z;
					foreach (Element item3 in list3)
					{
						if ((item3 is FamilyInstance || item3 is Wall || item3 is Floor) && !BeamDetailingCommand.T3VUZbbsgom(item3))
						{
							BoundingBoxXYZ boundingBoxXYZ3 = item3.get_BoundingBox((View)null);
							if (boundingBoxXYZ3 != null && boundingBoxXYZ3.Min.Z <= z2 + 0.6 && boundingBoxXYZ3.Max.Z >= z - 0.6)
							{
								list.Add(item3);
							}
						}
					}
				}
			}
			List<qBu1c73Uy2Mxx41gltmh> list4 = new List<qBu1c73Uy2Mxx41gltmh>();
			List<SecondaryBeamInfo> list5 = new List<SecondaryBeamInfo>();
			List<double> list6 = new List<double> { 0.0 };
			foreach (TXPEIX3UQL4cYVHfYAUw item4 in list_0)
			{
				list6.Add(item4.EndStationFt);
			}
			foreach (Element item5 in list)
			{
				if (!ucvsU6jxlET(item5, list_0, func_0, func_1, out var Ngr3UFBHr2r, out var double_, out var double_2, out var double_3, out var beamDetailSupportType_))
				{
					continue;
				}
				TXPEIX3UQL4cYVHfYAUw tXPEIX3UQL4cYVHfYAUw = list_0.FirstOrDefault((TXPEIX3UQL4cYVHfYAUw s) => !(Ngr3UFBHr2r < s.StartStationFt - 1.5) && Ngr3UFBHr2r <= s.EndStationFt + 1.5) ?? list_0[0];
				bool flag2 = beamDetailSupportType_ == BeamDetailSupportType.Beam;
				bool flag3 = list6.Any((double j) => Math.Abs(j - Ngr3UFBHr2r) <= 1.8);
				bool flag4 = false;
				if (flag2)
				{
					if (double_3 >= tXPEIX3UQL4cYVHfYAUw.HeightMm - 1.0)
					{
						if (!flag3 && double_2 < tXPEIX3UQL4cYVHfYAUw.WidthMm - 1.0)
						{
							flag4 = true;
						}
					}
					else
					{
						flag4 = true;
					}
					if (!(Ngr3UFBHr2r > 1.5) || Ngr3UFBHr2r >= endStationFt - 1.5)
					{
						flag4 = false;
					}
				}
				if (!flag4)
				{
					list4.Add(new qBu1c73Uy2Mxx41gltmh
					{
						StationFt = Math.Max(0.0, Math.Min(endStationFt, Ngr3UFBHr2r)),
						WidthMm = ((!flag2) ? double_ : double_2),
						SectionWidthMm = double_2,
						HeightMm = ((!flag2) ? 0.0 : double_3),
						SectionHeightMm = double_3,
						SupportType = beamDetailSupportType_,
						Element = item5
					});
					continue;
				}
				Parameter parameter = item5.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_03f8;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_03f8;
				IL_03f8:
				string mark = (string)obj;
				list5.Add(new SecondaryBeamInfo
				{
					Element = item5,
					CenterParam = Math.Max(0.0, Math.Min(endStationFt, Ngr3UFBHr2r)),
					Width = ((double_2 <= 0.0) ? double_ : double_2),
					Height = double_3,
					Mark = mark
				});
			}
			foreach (double tpy3Up9tYCN in list6)
			{
				if (!list4.Any((qBu1c73Uy2Mxx41gltmh n) => Math.Abs(n.StationFt - tpy3Up9tYCN) <= 1.6))
				{
					SecondaryBeamInfo secondaryBeamInfo = list5.FirstOrDefault((SecondaryBeamInfo sb) => Math.Abs(sb.CenterParam - tpy3Up9tYCN) <= 1.6);
					if (secondaryBeamInfo == null)
					{
						bool flag5 = !(tpy3Up9tYCN > 0.1) || tpy3Up9tYCN >= endStationFt - 0.1;
						list4.Add(new qBu1c73Uy2Mxx41gltmh
						{
							StationFt = tpy3Up9tYCN,
							WidthMm = ((!flag5) ? 300 : 0),
							SectionWidthMm = ((!flag5) ? 300 : 0),
							HeightMm = ((!flag5) ? list_0[0].HeightMm : 0.0),
							SectionHeightMm = ((!flag5) ? list_0[0].HeightMm : 0.0),
							SupportType = ((!flag5) ? BeamDetailSupportType.Beam : BeamDetailSupportType.Cantilever),
							Element = null
						});
					}
					else
					{
						list5.Remove(secondaryBeamInfo);
						list4.Add(new qBu1c73Uy2Mxx41gltmh
						{
							StationFt = tpy3Up9tYCN,
							WidthMm = secondaryBeamInfo.Width,
							SectionWidthMm = secondaryBeamInfo.Width,
							HeightMm = secondaryBeamInfo.Height,
							SectionHeightMm = secondaryBeamInfo.Height,
							SupportType = BeamDetailSupportType.Beam,
							Element = secondaryBeamInfo.Element
						});
					}
				}
			}
			list4 = list4.OrderBy((qBu1c73Uy2Mxx41gltmh n) => n.StationFt).ToList();
			List<qBu1c73Uy2Mxx41gltmh> vtF3UoSgC8D = new List<qBu1c73Uy2Mxx41gltmh>();
			foreach (qBu1c73Uy2Mxx41gltmh item6 in list4)
			{
				if (vtF3UoSgC8D.Count != 0)
				{
					qBu1c73Uy2Mxx41gltmh qBu1c73Uy2Mxx41gltmh2 = vtF3UoSgC8D.Last();
					if ((item6.StationFt - qBu1c73Uy2Mxx41gltmh2.StationFt) * 304.8 >= 450.0)
					{
						vtF3UoSgC8D.Add(item6);
					}
					else if ((item6.Element != null && qBu1c73Uy2Mxx41gltmh2.Element == null) || (item6.SupportType != BeamDetailSupportType.Beam && qBu1c73Uy2Mxx41gltmh2.SupportType == BeamDetailSupportType.Beam))
					{
						vtF3UoSgC8D[vtF3UoSgC8D.Count - 1] = item6;
					}
				}
				else
				{
					vtF3UoSgC8D.Add(item6);
				}
			}
			list5.RemoveAll((SecondaryBeamInfo sb) => vtF3UoSgC8D.Any((qBu1c73Uy2Mxx41gltmh n) => Math.Abs(sb.CenterParam - n.StationFt) * 304.8 <= Math.Max(300.0, n.WidthMm / 2.0 + sb.Width / 2.0)));
			List<BeamSpanModel> list7 = new List<BeamSpanModel>();
			List<string> list8 = new List<string>();
			int num5 = 0;
			for (int num6 = 0; num6 < vtF3UoSgC8D.Count - 1; num6++)
			{
				qBu1c73Uy2Mxx41gltmh qBu1c73Uy2Mxx41gltmh3 = vtF3UoSgC8D[num6];
				qBu1c73Uy2Mxx41gltmh qBu1c73Uy2Mxx41gltmh4 = vtF3UoSgC8D[num6 + 1];
				double num7 = (qBu1c73Uy2Mxx41gltmh4.StationFt - qBu1c73Uy2Mxx41gltmh3.StationFt) * 304.8;
				if (num7 >= 100.0)
				{
					double DkF3LsFbJJv = 0.5 * (qBu1c73Uy2Mxx41gltmh3.StationFt + qBu1c73Uy2Mxx41gltmh4.StationFt);
					TXPEIX3UQL4cYVHfYAUw tXPEIX3UQL4cYVHfYAUw2 = list_0.FirstOrDefault((TXPEIX3UQL4cYVHfYAUw s) => !(DkF3LsFbJJv < s.StartStationFt - 0.1) && DkF3LsFbJJv <= s.EndStationFt + 0.1) ?? list_0.OrderBy((TXPEIX3UQL4cYVHfYAUw s) => Math.Abs(0.5 * (s.StartStationFt + s.EndStationFt) - DkF3LsFbJJv)).First();
					XYZ xYZ2 = yGSsU0MnbWi(list_0, qBu1c73Uy2Mxx41gltmh3.StationFt);
					XYZ xYZ3 = yGSsU0MnbWi(list_0, qBu1c73Uy2Mxx41gltmh4.StationFt);
					List<Curve> list9 = F2jsU2l5Oy0(list_0, qBu1c73Uy2Mxx41gltmh3.StationFt, qBu1c73Uy2Mxx41gltmh4.StationFt);
					List<XYZ> planTessellatedPointsFt = yjasUfsiJJ0(list9, xYZ2, xYZ3);
					bool isSpline = !(tXPEIX3UQL4cYVHfYAUw2.OrientedCurve is Arc);
					double num8 = ((!(tXPEIX3UQL4cYVHfYAUw2.OrientedCurve is Arc arc)) ? (num * 304.8) : (arc.Radius * 304.8));
					XYZ arcCenterFt = ((!(tXPEIX3UQL4cYVHfYAUw2.OrientedCurve is Arc arc2)) ? xYZ : arc2.Center);
					double value = ((num8 <= 1.0) ? 0.0 : (num7 / num8 * (180.0 / Math.PI)));
					BeamSpanModel item = new BeamSpanModel
					{
						Index = num5,
						BeamElement = tXPEIX3UQL4cYVHfYAUw2.Beam,
						StartPoint = xYZ2,
						EndPoint = xYZ3,
						Mark = tXPEIX3UQL4cYVHfYAUw2.Mark,
						Width = ((tXPEIX3UQL4cYVHfYAUw2.WidthMm <= 0.0) ? 300.0 : tXPEIX3UQL4cYVHfYAUw2.WidthMm),
						Height = ((tXPEIX3UQL4cYVHfYAUw2.HeightMm <= 0.0) ? 500.0 : tXPEIX3UQL4cYVHfYAUw2.HeightMm),
						Length = Math.Round(num7, 1),
						LeftSupportWidth = qBu1c73Uy2Mxx41gltmh3.WidthMm,
						RightSupportWidth = qBu1c73Uy2Mxx41gltmh4.WidthMm,
						LeftSupportHeight = qBu1c73Uy2Mxx41gltmh3.HeightMm,
						RightSupportHeight = qBu1c73Uy2Mxx41gltmh4.HeightMm,
						LeftSupportType = qBu1c73Uy2Mxx41gltmh3.SupportType,
						RightSupportType = qBu1c73Uy2Mxx41gltmh4.SupportType,
						LeftSupportSectionWidth = qBu1c73Uy2Mxx41gltmh3.SectionWidthMm,
						RightSupportSectionWidth = qBu1c73Uy2Mxx41gltmh4.SectionWidthMm,
						LeftSupportSectionHeight = qBu1c73Uy2Mxx41gltmh3.SectionHeightMm,
						RightSupportSectionHeight = qBu1c73Uy2Mxx41gltmh4.SectionHeightMm,
						IsCurved = true,
						IsSpline = isSpline,
						ArcRadiusMm = Math.Round(num8, 1),
						SweepAngleDeg = Math.Round(value, 2),
						ArcCenterFt = arcCenterFt,
						PlanTessellatedPointsFt = planTessellatedPointsFt,
						SpanCenterlineCurvesFt = list9
					};
					list7.Add(item);
					num5++;
				}
			}
			if (list7.Count != 0)
			{
				for (int num9 = 0; num9 <= list7.Count; num9++)
				{
					list8.Add((num9 + 1).ToString());
				}
				FamilyInstance beam = list_0[0].Beam;
				string name = WMLsUQLbvbQ(list_0);
				return new BeamGroupModel
				{
					Index = int_0,
					Name = name,
					Direction = "Curve",
					BeamWidth = list7[0].Width,
					BeamHeight = list7.Max((BeamSpanModel s) => s.Height),
					Cover = 25.0,
					LevelName = ((func_2 == null) ? "Unknown" : func_2(beam)),
					Spans = list7,
					SupportLabels = list8,
					SecondaryBeams = list5.OrderBy((SecondaryBeamInfo sb) => sb.CenterParam).ToList(),
					HostElement = beam,
					BeamElementIds = list_0.Select((TXPEIX3UQL4cYVHfYAUw s) => s.Beam.Id).Distinct().ToList(),
					IsCurved = true,
					IsSpline = list7.Any((BeamSpanModel s) => s.IsSpline),
					ArcRadiusMm = list7[0].ArcRadiusMm
				};
			}
			return null;
		}
		return null;
	}

	private static string WMLsUQLbvbQ(List<TXPEIX3UQL4cYVHfYAUw> list_0)
	{
		List<string> list = (from s in list_0
			select s.Mark into m
			where !string.IsNullOrWhiteSpace(m)
			select m).Distinct().ToList();
		string value = list_0[0].Beam.Name ?? "DamCong";
		if (list.Count != 0)
		{
			if (list.Count <= 3)
			{
				return string.Join(", ", list);
			}
			return $"{value} ({list[0]}..{list[list.Count - 1]})";
		}
		return $"{value} ({list_0.Count} nhip)";
	}

	private static bool ucvsU6jxlET(Element element_0, List<TXPEIX3UQL4cYVHfYAUw> list_0, Func<Element, double> func_0, Func<Element, double> func_1, out double double_0, out double double_1, out double double_2, out double double_3, out BeamDetailSupportType beamDetailSupportType_0)
	{
		double_0 = 0.0;
		double_1 = 300.0;
		double_2 = 300.0;
		double_3 = 500.0;
		beamDetailSupportType_0 = BeamDetailSupportType.Column;
		if (element_0 == null || list_0 == null || list_0.Count == 0)
		{
			return false;
		}
		int num = element_0.Category?.Id.bqynAg4Pog4() ?? 0;
		bool flag = num == -2001320;
		bool flag2 = num == -2000011;
		if (num != -2001300)
		{
			if (!flag2)
			{
				if (!flag)
				{
					beamDetailSupportType_0 = BeamDetailSupportType.Column;
				}
				else
				{
					beamDetailSupportType_0 = BeamDetailSupportType.Beam;
				}
			}
			else
			{
				beamDetailSupportType_0 = BeamDetailSupportType.Wall;
			}
		}
		else
		{
			beamDetailSupportType_0 = BeamDetailSupportType.Foundation;
		}
		double_2 = func_0?.Invoke(element_0) ?? 300.0;
		double_3 = func_1?.Invoke(element_0) ?? 500.0;
		if (!(double_2 > 1.0))
		{
			double_2 = 300.0;
		}
		if (!(double_3 > 1.0))
		{
			double_3 = 500.0;
		}
		double num2 = ((list_0[0].WidthMm + double_2) / 2.0 + 350.0) / 304.8;
		if (!flag || !(element_0.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				if (qYYsUXx5xLP((!(element_0.Location is LocationPoint locationPoint)) ? new XYZ(0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X), 0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y), 0.0) : new XYZ(locationPoint.Point.X, locationPoint.Point.Y, 0.0), list_0, out var double_4, out var double_5))
				{
					if (double_5 <= num2)
					{
						double_0 = double_4;
						double_1 = double_2;
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		Curve curve = locationCurve.Curve;
		double num3 = double.MaxValue;
		double num4 = 0.0;
		XYZ xYZ = XYZ.BasisX;
		XYZ source = XYZ.BasisY;
		foreach (TXPEIX3UQL4cYVHfYAUw item in list_0)
		{
			if (IWIsUrkGFbH(item.OrientedCurve, curve, out var double_6, out var xyz_, out var xyz_2, out var double_7) && double_7 < num3)
			{
				num3 = double_7;
				num4 = item.StartStationFt + double_6;
				xYZ = xyz_;
				source = xyz_2;
			}
		}
		if (num3 <= 2.2)
		{
			double num5 = Math.Abs(xYZ.DotProduct(source));
			double num6 = Math.Sqrt(Math.Max(0.0, 1.0 - num5 * num5));
			if (num6 >= 0.25)
			{
				double_0 = num4;
				double_1 = Math.Min(double_2 / num6, double_2 * 3.0);
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool IWIsUrkGFbH(Curve curve_0, Curve curve_1, out double double_0, out XYZ xyz_0, out XYZ xyz_1, out double double_1)
	{
		double_0 = 0.0;
		xyz_0 = XYZ.BasisX;
		xyz_1 = XYZ.BasisY;
		double_1 = double.MaxValue;
		IList<XYZ> list = curve_0.Tessellate();
		IList<XYZ> list2 = curve_1.Tessellate();
		if (list == null || list.Count < 2 || list2 == null || list2.Count < 2)
		{
			return false;
		}
		double num = 0.0;
		for (int i = 0; i < list.Count - 1; i++)
		{
			XYZ xYZ = Fm8sUvHDslB(list[i]);
			XYZ xYZ2 = Fm8sUvHDslB(list[i + 1]);
			double num2 = xYZ.DistanceTo(xYZ2);
			if (!(num2 >= 1E-06))
			{
				continue;
			}
			XYZ xYZ3 = (xYZ2 - xYZ) / num2;
			for (int j = 0; j < list2.Count - 1; j++)
			{
				XYZ xYZ4 = Fm8sUvHDslB(list2[j]);
				XYZ xYZ5 = Fm8sUvHDslB(list2[j + 1]);
				double num3 = xYZ4.DistanceTo(xYZ5);
				if (num3 >= 1E-06)
				{
					XYZ xYZ6 = (xYZ5 - xYZ4) / num3;
					XYZ xyz_2 = ((j == 0) ? (xYZ4 - xYZ6 * 1.5) : xYZ4);
					XYZ xyz_3 = ((j != list2.Count - 2) ? xYZ5 : (xYZ5 + xYZ6 * 1.5));
					c6psUZaYJ2Z(xYZ, xYZ2, xyz_2, xyz_3, out var xyz_4, out var _, out var double_2);
					if (double_2 < double_1)
					{
						double_1 = double_2;
						double_0 = num + xYZ.DistanceTo(xyz_4);
						xyz_0 = xYZ3;
						xyz_1 = xYZ6;
					}
				}
			}
			num += num2;
		}
		return double_1 < double.MaxValue;
	}

	private static bool qYYsUXx5xLP(XYZ xyz_0, List<TXPEIX3UQL4cYVHfYAUw> list_0, out double double_0, out double double_1)
	{
		double_0 = 0.0;
		double_1 = double.MaxValue;
		foreach (TXPEIX3UQL4cYVHfYAUw item in list_0)
		{
			IList<XYZ> list = item.OrientedCurve.Tessellate();
			if (list == null || list.Count < 2)
			{
				continue;
			}
			double num = 0.0;
			for (int i = 0; i < list.Count - 1; i++)
			{
				XYZ xYZ = Fm8sUvHDslB(list[i]);
				XYZ xYZ2 = Fm8sUvHDslB(list[i + 1]) - xYZ;
				double length = xYZ2.GetLength();
				if (length >= 1E-06)
				{
					double num2 = Math.Max(0.0, Math.Min(1.0, (xyz_0 - xYZ).DotProduct(xYZ2 / length) / length));
					XYZ source = xYZ + xYZ2 * num2;
					double num3 = xyz_0.DistanceTo(source);
					if (!(num3 >= double_1))
					{
						double_1 = num3;
						double_0 = item.StartStationFt + num + num2 * length;
					}
					num += length;
				}
			}
		}
		return double_1 < double.MaxValue;
	}

	private static XYZ yGSsU0MnbWi(List<TXPEIX3UQL4cYVHfYAUw> list_0, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return XYZ.Zero;
		}
		foreach (TXPEIX3UQL4cYVHfYAUw item in list_0)
		{
			if (!(double_0 > item.EndStationFt + 0.0001))
			{
				double num = Math.Max(0.0, Math.Min(item.LengthFt, double_0 - item.StartStationFt));
				double val = ((item.LengthFt <= 1E-06) ? 0.0 : (num / item.LengthFt));
				return item.OrientedCurve.Evaluate(Math.Max(0.0, Math.Min(1.0, val)), normalized: true);
			}
		}
		return list_0.Last().OrientedCurve.GetEndPoint(1);
	}

	private static List<Curve> F2jsU2l5Oy0(List<TXPEIX3UQL4cYVHfYAUw> list_0, double double_0, double double_1)
	{
		List<Curve> list = new List<Curve>();
		if (list_0 == null || list_0.Count == 0 || !(double_1 > double_0 + 0.0001))
		{
			return list;
		}
		foreach (TXPEIX3UQL4cYVHfYAUw item in list_0)
		{
			double num = Math.Max(double_0, item.StartStationFt);
			double num2 = Math.Min(double_1, item.EndStationFt);
			if (num2 - num <= 0.02)
			{
				continue;
			}
			double num3 = Math.Max(0.0, Math.Min(1.0, (num - item.StartStationFt) / Math.Max(1E-06, item.LengthFt)));
			double num4 = Math.Max(0.0, Math.Min(1.0, (num2 - item.StartStationFt) / Math.Max(1E-06, item.LengthFt)));
			if (num4 - num3 <= 0.0001)
			{
				continue;
			}
			try
			{
				if (num3 > 0.01 || !(num4 >= 0.99))
				{
					Curve curve = item.OrientedCurve.Clone();
					double endParameter = curve.GetEndParameter(0);
					double endParameter2 = curve.GetEndParameter(1);
					curve.MakeBound(endParameter + num3 * (endParameter2 - endParameter), endParameter + num4 * (endParameter2 - endParameter));
					list.AddRange(VsusUPpvijX(curve));
				}
				else
				{
					list.AddRange(VsusUPpvijX(item.OrientedCurve));
				}
			}
			catch
			{
				list.AddRange(VsusUPpvijX(item.OrientedCurve));
			}
		}
		if (list.Count == 0)
		{
			TXPEIX3UQL4cYVHfYAUw tXPEIX3UQL4cYVHfYAUw = list_0.OrderBy((TXPEIX3UQL4cYVHfYAUw s) => Math.Abs(0.5 * (s.StartStationFt + s.EndStationFt) - 0.5 * (double_0 + double_1))).First();
			list.AddRange(VsusUPpvijX(tXPEIX3UQL4cYVHfYAUw.OrientedCurve));
		}
		return list;
	}

	private static List<XYZ> yjasUfsiJJ0(List<Curve> list_0, object object_1, object object_2)
	{
		List<XYZ> list = new List<XYZ>();
		if (list_0 != null)
		{
			foreach (Curve item in list_0)
			{
				if (item == null)
				{
					continue;
				}
				IList<XYZ> list2 = item.Tessellate();
				if (list2 == null || list2.Count == 0)
				{
					continue;
				}
				for (int i = 0; i < list2.Count; i++)
				{
					if (list.Count == 0 || list.Last().DistanceTo(list2[i]) > 0.01)
					{
						list.Add(list2[i]);
					}
				}
			}
		}
		if (list.Count < 2)
		{
			list.Clear();
			list.Add((XYZ)object_1);
			list.Add((XYZ)object_2);
		}
		return list;
	}

	internal static bool WIOotbwHvOGJL76thvnT()
	{
		return DEfnoswHb2DCNKsUGJYA == null;
	}
}
