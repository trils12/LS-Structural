using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

internal static class FloorContourDecomposer
{
	internal sealed class c4ODP1vt7XtNmUHgyGNb
	{
		internal List<double[][]> Panels = new List<double[][]>();

		internal int f7mvtOTECxr;

		internal double Area;

		internal static object OVcUdFIcFWdDVAiAn4hZ;

		internal static bool C5R0DwIcYPWky35QZkUp()
		{
			return OVcUdFIcFWdDVAiAn4hZ == null;
		}
	}

	private static object NqOBD76XZ4R4cEssXlmC;

	internal static double Area(object p)
	{
		double num = 0.0;
		for (int i = 1; i + 1 < ((Array)p).Length; i++)
		{
			num += (((double[])((object[])p)[i])[0] - ((double[])((object[])p)[0])[0]) * (((double[])((object[])p)[i + 1])[1] - ((double[])((object[])p)[0])[1]) - (((double[])((object[])p)[i])[1] - ((double[])((object[])p)[0])[1]) * (((double[])((object[])p)[i + 1])[0] - ((double[])((object[])p)[0])[0]);
		}
		return Math.Abs(num) / 2.0;
	}

	private static bool Ffejl2BHIkC(object object_1, object object_2)
	{
		bool flag = false;
		int num = 0;
		int num2 = ((Array)object_2).Length - 1;
		while (num < ((Array)object_2).Length)
		{
			double[] array = (double[])((object[])object_2)[num];
			double[] array2 = (double[])((object[])object_2)[num2];
			if (array[1] > ((double[])object_1)[1] != array2[1] > ((double[])object_1)[1] && ((double[])object_1)[0] < (array2[0] - array[0]) * (((double[])object_1)[1] - array[1]) / (array2[1] - array[1]) + array[0])
			{
				flag = !flag;
			}
			num2 = num++;
		}
		return flag;
	}

	private static bool WrHjlf0ZjHK(object object_1, object object_2, object object_3)
	{
		double num = ((double[])object_3)[0] - ((double[])object_2)[0];
		double num2 = ((double[])object_3)[1] - ((double[])object_2)[1];
		if (Math.Abs(num * (((double[])object_1)[1] - ((double[])object_2)[1]) - num2 * (((double[])object_1)[0] - ((double[])object_2)[0])) > 1E-08 * Math.Sqrt(num * num + num2 * num2) || !(((double[])object_1)[0] >= Math.Min(((double[])object_2)[0], ((double[])object_3)[0]) - 1E-08) || !(((double[])object_1)[0] <= Math.Max(((double[])object_2)[0], ((double[])object_3)[0]) + 1E-08) || !(((double[])object_1)[1] >= Math.Min(((double[])object_2)[1], ((double[])object_3)[1]) - 1E-08))
		{
			return false;
		}
		return ((double[])object_1)[1] <= Math.Max(((double[])object_2)[1], ((double[])object_3)[1]) + 1E-08;
	}

	internal static c4ODP1vt7XtNmUHgyGNb Split(IList<double[][]> rings)
	{
		if (rings.Count == 0 || rings.Sum((double[][] r) => r.Length) > 4000)
		{
			throw new InvalidOperationException("Empty or excessive contours");
		}
		foreach (double[][] ring in rings)
		{
			if (!SlabBoundaryAligner.FHPjlBdic3k(ring))
			{
				throw new InvalidOperationException("Invalid floor contour");
			}
		}
		for (int num = 0; num < rings.Count; num++)
		{
			for (int num2 = num + 1; num2 < rings.Count; num2++)
			{
				for (int num3 = 0; num3 < rings[num].Length; num3++)
				{
					for (int num4 = 0; num4 < rings[num2].Length; num4++)
					{
						double[] array = rings[num][num3];
						double[] array2 = rings[num][(num3 + 1) % rings[num].Length];
						double[] array3 = rings[num2][num4];
						double[] array4 = rings[num2][(num4 + 1) % rings[num2].Length];
						if (GridSnapHelper.bQXjlJMTuJD(array[0], array[1], array2[0], array2[1], array3[0], array3[1], array4[0], array4[1], out var _, out var _) || WrHjlf0ZjHK(array, array3, array4) || WrHjlf0ZjHK(array2, array3, array4) || WrHjlf0ZjHK(array3, array, array2) || WrHjlf0ZjHK(array4, array, array2))
						{
							throw new InvalidOperationException("Contours intersect or touch");
						}
					}
				}
			}
		}
		c4ODP1vt7XtNmUHgyGNb c4ODP1vt7XtNmUHgyGNb2 = new c4ODP1vt7XtNmUHgyGNb();
		for (int num5 = 0; num5 < rings.Count; num5++)
		{
			int num6 = 0;
			for (int num7 = 0; num7 < rings.Count; num7++)
			{
				if (num5 != num7 && Ffejl2BHIkC(rings[num5][0], rings[num7]))
				{
					num6++;
				}
			}
			if (num6 % 2 == 1)
			{
				c4ODP1vt7XtNmUHgyGNb2.f7mvtOTECxr++;
			}
			c4ODP1vt7XtNmUHgyGNb2.Area += (double)((num6 % 2 == 0) ? 1 : (-1)) * Area(rings[num5]);
		}
		List<double> list = (from x in rings.SelectMany((double[][] r) => r.Select((double[] p) => p[0])).Distinct()
			orderby x
			select x).ToList();
		List<double[][]> source = rings.SelectMany((double[][] r) => r.Select((double[] p, int i) => new double[2][]
		{
			p,
			r[(i + 1) % r.Length]
		})).ToList();
		for (int num8 = 0; num8 + 1 < list.Count; num8++)
		{
			double num9 = list[num8];
			double num10 = list[num8 + 1];
			double AeevtkfH6jN = (num9 + num10) / 2.0;
			if (!(num10 - num9 >= 1E-08))
			{
				continue;
			}
			List<double[][]> list2 = (from e in source
				where !(AeevtkfH6jN <= Math.Min(e[0][0], e[1][0])) && AeevtkfH6jN < Math.Max(e[0][0], e[1][0])
				orderby Y(e, AeevtkfH6jN)
				select e).ToList();
			if (list2.Count % 2 == 0)
			{
				for (int num11 = 0; num11 < list2.Count; num11 += 2)
				{
					double[][] edge = list2[num11];
					double[][] edge2 = list2[num11 + 1];
					double[][] array5 = new double[4][]
					{
						new double[3]
						{
							num9,
							Y(edge, num9),
							0.0
						},
						new double[3]
						{
							num10,
							Y(edge, num10),
							0.0
						},
						new double[3]
						{
							num10,
							Y(edge2, num10),
							0.0
						},
						new double[3]
						{
							num9,
							Y(edge2, num9),
							0.0
						}
					};
					List<double[]> list3 = new List<double[]>();
					double[][] array6 = array5;
					foreach (double[] array7 in array6)
					{
						if (list3.Count == 0 || Distance(array7, list3.Last()) > 1E-08)
						{
							list3.Add(array7);
						}
					}
					if (list3.Count > 1 && Distance(list3[0], list3.Last()) < 1E-08)
					{
						list3.RemoveAt(list3.Count - 1);
					}
					if (list3.Count >= 3 && !(Area(list3.ToArray()) < 1E-08))
					{
						c4ODP1vt7XtNmUHgyGNb2.Panels.Add(list3.ToArray());
						if (c4ODP1vt7XtNmUHgyGNb2.Panels.Count > 1000)
						{
							throw new InvalidOperationException("Too many floor strips");
						}
					}
				}
				continue;
			}
			throw new InvalidOperationException("Open contour during decomposition");
		}
		double num13 = ((IEnumerable<double[][]>)c4ODP1vt7XtNmUHgyGNb2.Panels).Sum((Func<double[][], double>)Area);
		if (c4ODP1vt7XtNmUHgyGNb2.Panels.Count == 0 || !(Math.Abs(num13 - c4ODP1vt7XtNmUHgyGNb2.Area) <= Math.Max(1E-07, c4ODP1vt7XtNmUHgyGNb2.Area * 1E-07)))
		{
			throw new InvalidOperationException("Floor area conservation failed");
		}
		List<double[]> lcDvtaOWIDf = c4ODP1vt7XtNmUHgyGNb2.Panels.SelectMany((double[][] p) => p).ToList();
		c4ODP1vt7XtNmUHgyGNb2.Panels = c4ODP1vt7XtNmUHgyGNb2.Panels.Select((double[][] panel) =>
		{
			List<double[]> list4 = new List<double[]>();
			for (int i = 0; i < panel.Length; i++)
			{
				double[] a = panel[i];
				double[] b = panel[(i + 1) % panel.Length];
				foreach (double[] item in from p in lcDvtaOWIDf
					where WrHjlf0ZjHK(p, a, b) && Distance(p, b) > 1E-08
					orderby Distance(p, a)
					select p)
				{
					if (list4.Count == 0 || Distance(item, list4.Last()) > 1E-08)
					{
						list4.Add(item);
					}
				}
			}
			return list4.ToArray();
		}).ToList();
		return c4ODP1vt7XtNmUHgyGNb2;
	}

	private static double Distance(object a, object b)
	{
		return Math.Sqrt(Math.Pow(((double[])a)[0] - ((double[])b)[0], 2.0) + Math.Pow(((double[])a)[1] - ((double[])b)[1], 2.0));
	}

	private static double Y(object edge, double x)
	{
		return ((double[])((object[])edge)[0])[1] + (x - ((double[])((object[])edge)[0])[0]) * (((double[])((object[])edge)[1])[1] - ((double[])((object[])edge)[0])[1]) / (((double[])((object[])edge)[1])[0] - ((double[])((object[])edge)[0])[0]);
	}

	internal static bool MEvWo26XPW8tBAZ9pc2n()
	{
		return NqOBD76XZ4R4cEssXlmC == null;
	}
}
