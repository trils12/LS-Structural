using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public class InteractionSurface
{
	[CompilerGenerated]
	private double[,,] c6INLcNuFg1;

	[CompilerGenerated]
	private double[] hQbNLTePNNX;

	[CompilerGenerated]
	private double[] S4FNL34PaSZ;

	[CompilerGenerated]
	private double EZJNLZKQtR0;

	[CompilerGenerated]
	private double nDmNLPxALad;

	[CompilerGenerated]
	private double NhLNLRptc9S;

	private static object iJn3fc6qHJXxnmtM1XLs;

	public double[,,] Pts
	{
		[CompilerGenerated]
		get
		{
			return c6INLcNuFg1;
		}
		[CompilerGenerated]
		set
		{
			c6INLcNuFg1 = value;
		}
	}

	public double[] Beta
	{
		[CompilerGenerated]
		get
		{
			return hQbNLTePNNX;
		}
		[CompilerGenerated]
		set
		{
			hQbNLTePNNX = value;
		}
	}

	public double[] Phi
	{
		[CompilerGenerated]
		get
		{
			return S4FNL34PaSZ;
		}
		[CompilerGenerated]
		set
		{
			S4FNL34PaSZ = value;
		}
	}

	public double Ag
	{
		[CompilerGenerated]
		get
		{
			return EZJNLZKQtR0;
		}
		[CompilerGenerated]
		set
		{
			EZJNLZKQtR0 = value;
		}
	}

	public double Rb
	{
		[CompilerGenerated]
		get
		{
			return nDmNLPxALad;
		}
		[CompilerGenerated]
		set
		{
			nDmNLPxALad = value;
		}
	}

	public double URef
	{
		[CompilerGenerated]
		get
		{
			return NhLNLRptc9S;
		}
		[CompilerGenerated]
		set
		{
			NhLNLRptc9S = value;
		}
	}

	public double N0Comp => KEONLxTppsh(Pts.GetLength(1) - 1);

	public double N0Tens => KEONLxTppsh(0);

	private double KEONLxTppsh(int int_0)
	{
		int length = Pts.GetLength(0);
		double num = 0.0;
		for (int i = 0; i < length; i++)
		{
			num += Pts[i, int_0, 0];
		}
		return num / (double)length;
	}

	public (double, double) ie6NLm9oqKM()
	{
		double num = Rb * Ag;
		return (num, num * URef);
	}

	public List<double[][]> b6kNLjcc7sk()
	{
		return (from t in enkNLNsy3RU()
			select t.Points).ToList();
	}

	public List<InteractionSurfaceTriangle> enkNLNsy3RU()
	{
		int length = Pts.GetLength(0);
		int length2 = Pts.GetLength(1);
		List<InteractionSurfaceTriangle> list = new List<InteractionSurfaceTriangle>();
		for (int i = 0; i < length; i++)
		{
			int num = (i + 1) % length;
			for (int j = 0; j < length2 - 1; j++)
			{
				double[] array = new double[3]
				{
					Pts[i, j, 0],
					Pts[i, j, 1],
					Pts[i, j, 2]
				};
				double[] array2 = new double[3]
				{
					Pts[num, j, 0],
					Pts[num, j, 1],
					Pts[num, j, 2]
				};
				double[] array3 = new double[3]
				{
					Pts[i, j + 1, 0],
					Pts[i, j + 1, 1],
					Pts[i, j + 1, 2]
				};
				double[] array4 = new double[3]
				{
					Pts[num, j + 1, 0],
					Pts[num, j + 1, 1],
					Pts[num, j + 1, 2]
				};
				list.Add(new InteractionSurfaceTriangle
				{
					Points = new double[3][] { array, array2, array3 },
					BetaIndex = i,
					PhiIndex = j,
					First = true
				});
				list.Add(new InteractionSurfaceTriangle
				{
					Points = new double[3][] { array2, array4, array3 },
					BetaIndex = i,
					PhiIndex = j,
					First = false
				});
			}
		}
		(double, double) tuple = ie6NLm9oqKM();
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		List<InteractionSurfaceTriangle> list2 = new List<InteractionSurfaceTriangle>();
		double num2 = 0.0;
		List<double> list3 = new List<double>(list.Count);
		foreach (InteractionSurfaceTriangle item3 in list)
		{
			double[][] points = item3.Points;
			double[] array5 = new double[3]
			{
				points[0][0] / item,
				points[0][1] / item2,
				points[0][2] / item2
			};
			double[] array6 = new double[3]
			{
				points[1][0] / item,
				points[1][1] / item2,
				points[1][2] / item2
			};
			double[] array7 = new double[3]
			{
				points[2][0] / item,
				points[2][1] / item2,
				points[2][2] / item2
			};
			double[] array8 = new double[3]
			{
				array6[0] - array5[0],
				array6[1] - array5[1],
				array6[2] - array5[2]
			};
			double[] array9 = new double[3]
			{
				array7[0] - array5[0],
				array7[1] - array5[1],
				array7[2] - array5[2]
			};
			double num3 = array8[1] * array9[2] - array8[2] * array9[1];
			double num4 = array8[2] * array9[0] - array8[0] * array9[2];
			double num5 = array8[0] * array9[1] - array8[1] * array9[0];
			double num6 = Math.Sqrt(num3 * num3 + num4 * num4 + num5 * num5);
			list3.Add(num6);
			if (num6 > num2)
			{
				num2 = num6;
			}
		}
		double num7 = 1E-10 * Math.Max(num2, 1E-30);
		for (int k = 0; k < list.Count; k++)
		{
			if (!(list3[k] <= num7))
			{
				list2.Add(list[k]);
			}
		}
		return list2;
	}

	internal static bool xXrr3q6qU12a6ldmGIlv()
	{
		return iJn3fc6qHJXxnmtM1XLs == null;
	}
}
