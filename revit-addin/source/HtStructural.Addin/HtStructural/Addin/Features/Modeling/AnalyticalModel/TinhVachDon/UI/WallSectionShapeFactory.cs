using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public static class WallSectionShapeFactory
{
	public class QUOwbXBEZD1LXLqha7Iq
	{
		[CompilerGenerated]
		private double PBEBEPB78Vm;

		[CompilerGenerated]
		private double UfEBERyjIdG;

		[CompilerGenerated]
		private double OdmBEJdtOYf;

		[CompilerGenerated]
		private int lHoBEDGvtLi;

		private static object UqvhApIXAjHHQC5WLT7g;

		public double MinCc
		{
			[CompilerGenerated]
			get
			{
				return PBEBEPB78Vm;
			}
			[CompilerGenerated]
			set
			{
				PBEBEPB78Vm = value;
			}
		}

		public double MinClear
		{
			[CompilerGenerated]
			get
			{
				return UfEBERyjIdG;
			}
			[CompilerGenerated]
			set
			{
				UfEBERyjIdG = value;
			}
		}

		public double MaxCcAdj
		{
			[CompilerGenerated]
			get
			{
				return OdmBEJdtOYf;
			}
			[CompilerGenerated]
			set
			{
				OdmBEJdtOYf = value;
			}
		}

		public int N
		{
			[CompilerGenerated]
			get
			{
				return lHoBEDGvtLi;
			}
			[CompilerGenerated]
			set
			{
				lHoBEDGvtLi = value;
			}
		}

		internal static bool jdV7keIXFX2wklaxx7r0()
		{
			return UqvhApIXAjHHQC5WLT7g == null;
		}
	}

	public static readonly string[] JkSNCagyKBp;

	internal static object EPrOux6qGnolnjo2bN3d;

	public static List<RectangularRegion> Rect(double L, double t)
	{
		return new List<RectangularRegion>
		{
			new RectangularRegion(L, t)
		};
	}

	public static List<RectangularRegion> DZjNCf6JvZ5(double double_0, double double_1, double double_2, double? nullable_0 = null)
	{
		double num = nullable_0 ?? double_2;
		return new List<RectangularRegion>
		{
			new RectangularRegion(double_0, double_2),
			new RectangularRegion(double_1, num, 0.0, num, 90.0)
		};
	}

	public static List<RectangularRegion> UWSNCI3pgm0(double double_0, double double_1, double double_2, double? nullable_0 = null)
	{
		double double_3 = nullable_0 ?? double_2;
		return new List<RectangularRegion>
		{
			new RectangularRegion(double_0, double_2),
			new RectangularRegion(double_1, double_3, double_2 / 2.0 - double_1 / 2.0, double_0, 90.0)
		};
	}

	public static List<RectangularRegion> yOJNCy4L5tu(double double_0, double double_1, double double_2, double? nullable_0 = null)
	{
		double num = nullable_0 ?? double_2;
		return new List<RectangularRegion>
		{
			new RectangularRegion(double_0, double_2),
			new RectangularRegion(double_1, num, 0.0, double_0, 90.0),
			new RectangularRegion(double_1, num, 0.0, num, 90.0)
		};
	}

	public static List<RectangularRegion> LjcNCSWSYDT(double double_0, double double_1, double double_2, double? nullable_0 = null)
	{
		double num = nullable_0 ?? double_2;
		return new List<RectangularRegion>
		{
			new RectangularRegion(double_0, double_2),
			new RectangularRegion(double_1, num, double_2 / 2.0 - double_1 / 2.0, double_0, 90.0),
			new RectangularRegion(double_1, num, double_2 / 2.0 - double_1 / 2.0, num, 90.0)
		};
	}

	public static List<RectangularRegion> unLNCWhfN5Z(double double_0, double double_1, double double_2)
	{
		return new List<RectangularRegion>
		{
			new RectangularRegion(double_0, double_2),
			new RectangularRegion(double_0, double_2, double_1 - double_2),
			new RectangularRegion(double_1, double_2, 0.0, double_0, 90.0),
			new RectangularRegion(double_1, double_2, 0.0, double_2, 90.0)
		};
	}

	public static bool bkeNC8f1G1t(string string_1)
	{
		return string_1 != "Chu nhat";
	}

	public static bool iOQNC5fcn5f(string string_1)
	{
		if (bkeNC8f1G1t(string_1))
		{
			return string_1 != "Hop kin";
		}
		return false;
	}

	public static List<RectangularRegion> gR4NCulOT8L(string string_1, double double_0, double double_1, double double_2, double double_3)
	{
		double? nullable_ = ((double_3 <= 0.0) ? ((double?)null) : new double?(double_3));
		return string_1 switch
		{
			"Chu L" => DZjNCf6JvZ5(double_0, double_2, double_1, nullable_), 
			"Chu T" => UWSNCI3pgm0(double_0, double_2, double_1, nullable_), 
			"Chu C (loi thang)" => yOJNCy4L5tu(double_0, double_2, double_1, nullable_), 
			"Chu I (2 canh)" => LjcNCSWSYDT(double_0, double_2, double_1, nullable_), 
			"Hop kin" => unLNCWhfN5Z(double_0, double_2, double_1), 
			_ => Rect(double_0, double_1), 
		};
	}

	public static List<SectionBar> l2FNC1M4Hhe(List<RectangularRegion> list_0, double double_0 = 30.0, double double_1 = 20.0, int int_0 = 6, int int_1 = 3, double? nullable_0 = null)
	{
		double double_2 = nullable_0 ?? (double_1 + 25.0);
		double num = double_0 + double_1 / 2.0;
		List<(double, double, double)> list = new List<(double, double, double)>();
		foreach (RectangularRegion item3 in list_0)
		{
			double num2 = item3.AlphaDeg * Math.PI / 180.0;
			double num3 = Math.Cos(num2);
			double num4 = Math.Sin(num2);
			double num5 = num;
			double num6 = item3.B - num;
			double num7 = num;
			double num8 = item3.L - num;
			if (!(num6 >= num5))
			{
				num5 = (num6 = item3.B / 2.0);
			}
			if (!(num8 >= num7))
			{
				num7 = (num8 = item3.L / 2.0);
			}
			int int_2 = Math.Max(2, int_0);
			int int_3 = Math.Max(2, int_1);
			double[] array = ((!(num8 <= num7)) ? I2ENCgY3XH6(num7, num8, int_2) : new double[1] { num7 });
			double[] array2 = ((!(num6 <= num5)) ? I2ENCgY3XH6(num5, num6, int_3) : new double[1] { num5 });
			List<(double, double)> list2 = new List<(double, double)>();
			double[] array3 = new double[2] { num5, num6 };
			foreach (double item in array3)
			{
				double[] array4 = array;
				foreach (double item2 in array4)
				{
					list2.Add((item, item2));
				}
			}
			for (int k = 1; k < array2.Length - 1; k++)
			{
				list2.Add((array2[k], num7));
				list2.Add((array2[k], num8));
			}
			foreach (var item4 in list2)
			{
				list.Add((item3.X0 + item4.Item1 * num3 + item4.Item2 * num4, item3.Y0 - item4.Item1 * num4 + item4.Item2 * num3, double_1));
			}
		}
		return lk0NCOrnfSZ(list, double_2);
	}

	public static List<SectionBar> s1CNC7bbxqf(List<RectangularRegion> list_0, double double_0 = 30.0, double double_1 = 12.0, double double_2 = 200.0, double? nullable_0 = null, double double_3 = 0.0, int int_0 = 0, int? nullable_1 = null, double? nullable_2 = null, double? nullable_3 = null, int? nullable_4 = null)
	{
		double double_4 = nullable_2 ?? (Math.Max(double_1, nullable_0.GetValueOrDefault()) + 25.0);
		List<(double, double, double)> list = new List<(double, double, double)>();
		bool flag = nullable_0.HasValue && nullable_0.Value > 0.0 && int_0 > 0 && double_3 > 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			RectangularRegion rectangularRegion = list_0[i];
			double num = rectangularRegion.AlphaDeg * Math.PI / 180.0;
			double num2 = Math.Cos(num);
			double num3 = Math.Sin(num);
			List<(double, double)> list2 = new List<(double, double)>();
			double num4 = ((i > 0 && nullable_3.HasValue && !(nullable_3.Value <= 0.0)) ? nullable_3.Value : double_1);
			int? num5 = ((i > 0 && nullable_4.HasValue && nullable_4.Value > 0) ? new int?(nullable_4.Value) : nullable_1);
			if (!flag)
			{
				double num6 = double_0 + num4 / 2.0;
				double num7 = rectangularRegion.L - double_0 - num4 / 2.0;
				if (num7 > num6)
				{
					int num8 = ((!num5.HasValue) ? Math.Max(2, (int)Math.Round((num7 - num6) / double_2) + 1) : Math.Max(0, (int)Math.Ceiling((double)num5.Value / 2.0)));
					if (num8 > 0)
					{
						double[] array = ((num8 > 1) ? I2ENCgY3XH6(num6, num7, num8) : new double[1] { (num6 + num7) / 2.0 });
						foreach (double item in array)
						{
							list2.Add((item, num4));
						}
					}
				}
				else
				{
					list2.Add((rectangularRegion.L / 2.0, num4));
				}
			}
			else
			{
				double value = nullable_0.Value;
				int num9 = Math.Max(1, (int)Math.Ceiling((double)int_0 / 2.0));
				double num10 = double_0 + value / 2.0;
				double num11 = Math.Min(Math.Max(double_3 - value / 2.0, num10), rectangularRegion.L / 2.0);
				double[] array = ((num9 > 1 && !(num11 <= num10)) ? I2ENCgY3XH6(num10, num11, num9) : new double[1] { num10 });
				foreach (double num12 in array)
				{
					list2.Add((num12, value));
					list2.Add((rectangularRegion.L - num12, value));
				}
				double num13 = rectangularRegion.L - 2.0 * num11;
				int num14 = ((!num5.HasValue) ? Math.Max(0, Math.Max(1, (int)Math.Round(num13 / double_2)) - 1) : Math.Max(0, (int)Math.Ceiling((double)num5.Value / 2.0)));
				if (num14 > 0 && num13 > 0.0)
				{
					double[] array2 = I2ENCgY3XH6(num11, rectangularRegion.L - num11, num14 + 2);
					for (int k = 1; k < array2.Length - 1; k++)
					{
						list2.Add((array2[k], num4));
					}
				}
			}
			foreach (var item4 in list2)
			{
				double num15 = double_0 + item4.Item2 / 2.0;
				double[] array = ((!(rectangularRegion.B - 2.0 * num15 - item4.Item2 < Math.Max(item4.Item2, 25.0))) ? new double[2]
				{
					num15,
					rectangularRegion.B - num15
				} : new double[1] { rectangularRegion.B / 2.0 });
				foreach (double num16 in array)
				{
					double item2 = rectangularRegion.X0 + num16 * num2 + item4.Item1 * num3;
					double item3 = rectangularRegion.Y0 - num16 * num3 + item4.Item1 * num2;
					list.Add((item2, item3, item4.Item2));
				}
			}
		}
		return lk0NCOrnfSZ(list, double_4);
	}

	private static List<SectionBar> lk0NCOrnfSZ(List<(double, double, double)> list_0, double double_0)
	{
		List<(double, double, double)> list = new List<(double, double, double)>();
		double num = double_0 * double_0;
		foreach (var item in list_0)
		{
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				double num2 = item.Item1 - list[i].Item1;
				double num3 = item.Item2 - list[i].Item2;
				if (!(num2 * num2 + num3 * num3 >= num))
				{
					if (!(item.Item3 <= list[i].Item3))
					{
						list[i] = (list[i].Item1, list[i].Item2, item.Item3);
					}
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item);
			}
		}
		return list.Select(((double X, double Y, double d) k) => new SectionBar(k.X, k.Y, k.d)).ToList();
	}

	public static QUOwbXBEZD1LXLqha7Iq lpXNCq7Rj9G(List<SectionBar> list_0, List<SectionEdge> list_1 = null, double? nullable_0 = null)
	{
		int count = list_0.Count;
		if (count >= 2)
		{
			double num = double.PositiveInfinity;
			double num2 = double.PositiveInfinity;
			double num3 = 0.0;
			for (int i = 0; i < count; i++)
			{
				for (int j = i + 1; j < count; j++)
				{
					double num4 = list_0[i].X - list_0[j].X;
					double num5 = list_0[i].Y - list_0[j].Y;
					double num6 = Math.Sqrt(num4 * num4 + num5 * num5);
					if (!(num6 >= num))
					{
						num = num6;
					}
					double num7 = num6 - (list_0[i].Dia + list_0[j].Dia) / 2.0;
					if (!(num7 >= num2))
					{
						num2 = num7;
					}
				}
			}
			if (list_1 == null || list_1.Count <= 0 || !nullable_0.HasValue)
			{
				bool flag = false;
				bool[] array = new bool[2] { false, true };
				foreach (bool FPCBE6TKWIS in array)
				{
					foreach (IGrouping<double, SectionBar> item in from p in list_0
						group p by Math.Round(((!FPCBE6TKWIS) ? p.Y : p.X) / 0.01))
					{
						List<double> list = (from p in item
							select FPCBE6TKWIS ? p.Y : p.X into v
							orderby v
							select v).ToList();
						for (int num8 = 1; num8 < list.Count; num8++)
						{
							num3 = Math.Max(num3, list[num8] - list[num8 - 1]);
							flag = true;
						}
					}
				}
				if (!flag)
				{
					num3 = double.PositiveInfinity;
				}
			}
			else
			{
				foreach (SectionEdge FjcBEG0C5Ns in list_1)
				{
					var list2 = (from p in list_0.Select((SectionBar bar) =>
						{
							Vec2 a = new Vec2(bar.X, bar.Y) - FjcBEG0C5Ns.A;
							double offset = nullable_0.Value + bar.Dia / 2.0;
							return new
							{
								Bar = bar,
								T = EdgeRebarLayoutGenerator.Dot(a, FjcBEG0C5Ns.Unit),
								D = EdgeRebarLayoutGenerator.Dot(a, FjcBEG0C5Ns.Normal),
								Offset = offset
							};
						})
						where !(Math.Abs(p.D - p.Offset) > 0.1) && p.T >= 0.0 - p.Offset - 0.1 && p.T <= FjcBEG0C5Ns.Length + p.Offset + 0.1
						orderby p.T
						select p).ToList();
					if (list2.Count != 0)
					{
						num3 = Math.Max(num3, Math.Max(0.0, list2[0].T - list2[0].Offset));
						num3 = Math.Max(num3, Math.Max(0.0, FjcBEG0C5Ns.Length - list2[list2.Count - 1].Offset - list2[list2.Count - 1].T));
						for (int num9 = 1; num9 < list2.Count; num9++)
						{
							num3 = Math.Max(num3, list2[num9].T - list2[num9 - 1].T);
						}
					}
					else
					{
						num3 = Math.Max(num3, Math.Max(0.0, FjcBEG0C5Ns.Length - 2.0 * nullable_0.Value));
					}
				}
			}
			return new QUOwbXBEZD1LXLqha7Iq
			{
				MinCc = num,
				MinClear = num2,
				MaxCcAdj = num3,
				N = count
			};
		}
		return new QUOwbXBEZD1LXLqha7Iq
		{
			MinCc = double.PositiveInfinity,
			MinClear = double.PositiveInfinity,
			MaxCcAdj = double.PositiveInfinity,
			N = count
		};
	}

	private static double[] I2ENCgY3XH6(double double_0, double double_1, int int_0)
	{
		if (int_0 >= 2)
		{
			double[] array = new double[int_0];
			double num = (double_1 - double_0) / (double)(int_0 - 1);
			for (int i = 0; i < int_0; i++)
			{
				array[i] = double_0 + (double)i * num;
			}
			return array;
		}
		return new double[1] { double_0 };
	}

	static WallSectionShapeFactory()
	{
		JkSNCagyKBp = new string[6] { "Chu nhat", "Chu L", "Chu T", "Chu C (loi thang)", "Chu I (2 canh)", "Hop kin" };
	}

	internal static bool aEZLAu6qhewMPTHBvl8v()
	{
		return EPrOux6qGnolnjo2bN3d == null;
	}
}
