using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;

public class SkylineMatrix
{
	[CompilerGenerated]
	private int zvyjo9igYe5;

	[CompilerGenerated]
	private int[] OAYjoxLki5W;

	[CompilerGenerated]
	private double[] wyCjomJ4N0T;

	internal static object saAlQ56uqQGQhk7jYHlH;

	public int Neq
	{
		[CompilerGenerated]
		get
		{
			return zvyjo9igYe5;
		}
		[CompilerGenerated]
		private set
		{
			zvyjo9igYe5 = value;
		}
	}

	public int[] Diag
	{
		[CompilerGenerated]
		get
		{
			return OAYjoxLki5W;
		}
		[CompilerGenerated]
		private set
		{
			OAYjoxLki5W = value;
		}
	}

	public double[] A
	{
		[CompilerGenerated]
		get
		{
			return wyCjomJ4N0T;
		}
		[CompilerGenerated]
		private set
		{
			wyCjomJ4N0T = value;
		}
	}

	public SkylineMatrix(int int_2)
	{
		Neq = int_2;
		Diag = new int[int_2];
	}

	public void L5gjoekT9VD(List<int[]> list_0, int int_2)
	{
		Neq = int_2;
		Diag = new int[int_2];
		int[] array = new int[int_2];
		for (int i = 0; i < int_2; i++)
		{
			array[i] = i;
		}
		foreach (int[] item in list_0)
		{
			int num = int_2;
			int[] array2 = item;
			foreach (int num2 in array2)
			{
				if (num2 >= 0 && num2 < num)
				{
					num = num2;
				}
			}
			array2 = item;
			foreach (int num3 in array2)
			{
				if (num3 >= 0 && num < array[num3])
				{
					array[num3] = num;
				}
			}
		}
		int num4 = 0;
		for (int k = 0; k < int_2; k++)
		{
			int num5 = k - array[k] + 1;
			num4 += num5;
			Diag[k] = num4 - 1;
		}
		A = new double[num4];
	}

	public void fEwjolYlPpy(double[,] double_1, int[] int_2)
	{
		int num = int_2.Length;
		for (int i = 0; i < num; i++)
		{
			int num2 = int_2[i];
			if (num2 < 0)
			{
				continue;
			}
			for (int j = 0; j < num; j++)
			{
				int num3 = int_2[j];
				if (num3 >= 0 && num3 >= num2)
				{
					int num4 = Diag[num3] - ((num3 != 0) ? Diag[num3 - 1] : (-1));
					int num5 = num3 - num4 + 1;
					if (num2 >= num5)
					{
						int num6 = Diag[num3] - (num3 - num2);
						A[num6] += double_1[i, j];
					}
				}
			}
		}
	}

	public void XIOjoMN0H4u()
	{
		if (A != null)
		{
			Array.Clear(A, 0, A.Length);
		}
	}

	internal static bool Ds0XyH6ugOtWTv5Tyoqa()
	{
		return saAlQ56uqQGQhk7jYHlH == null;
	}
}
