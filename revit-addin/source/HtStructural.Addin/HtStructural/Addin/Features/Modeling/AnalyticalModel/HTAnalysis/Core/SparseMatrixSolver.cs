using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class SparseMatrixSolver
{
	private sealed class AjlcErGP6loYbMQHGITL
	{
		public int N;

		public ulong uUCGPXOwYNS;

		public int[] Jm3GP0IRlYE = Array.Empty<int>();

		public int[] PQZGP2ghN9o = Array.Empty<int>();

		public double[][] y02GPfUjIdl = Array.Empty<double[]>();

		public double[] Ip1GPItrUWZ = Array.Empty<double>();

		internal static object r9Kok5I7mduZw3foskxS;

		public double[] WwxGPrerWrP(double[] double_2)
		{
			int n = N;
			double[] array = new double[n];
			for (int i = 0; i < n; i++)
			{
				array[i] = double_2[Jm3GP0IRlYE[i]];
			}
			for (int j = 0; j < n; j++)
			{
				double[] array2 = y02GPfUjIdl[j];
				int num = PQZGP2ghN9o[j];
				double num2 = array[j];
				int num3 = j - num;
				for (int k = 0; k < num3; k++)
				{
					num2 -= array2[k] * array[num + k];
				}
				array[j] = num2;
			}
			for (int l = 0; l < n; l++)
			{
				array[l] /= Ip1GPItrUWZ[l];
			}
			for (int num4 = n - 1; num4 >= 0; num4--)
			{
				double num5 = array[num4];
				if (Math.Abs(num5) >= 1E-18)
				{
					double[] array3 = y02GPfUjIdl[num4];
					int num6 = PQZGP2ghN9o[num4];
					int num7 = num4 - num6;
					for (int m = 0; m < num7; m++)
					{
						array[num6 + m] -= array3[m] * num5;
					}
				}
			}
			double[] array4 = new double[n];
			for (int num8 = 0; num8 < n; num8++)
			{
				array4[Jm3GP0IRlYE[num8]] = array[num8];
			}
			return array4;
		}

		internal static bool BZCGK1I7j6LwVZwNWIce()
		{
			return r9Kok5I7mduZw3foskxS == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public double[] b;

		public Dictionary<int, double>[] a;

		public int n;

		public int[][] NK0GP1XoOOK;

		public double[][] E2OGP7UlS6y;

		public double[] p;

		public double[] crpGPOaR1Xp;

		public Action<int> teQGPqKJDXy;

		private static _003C_003Ec__DisplayClass6_0 KgByeLI7Z1oUNJuc4t2t;

		internal double MgoGP8svJ9H(double[] sol)
		{
			double num = 0.0;
			double num2 = 0.0;
			for (int i = 0; i < n; i++)
			{
				double num3 = 0.0 - b[i];
				foreach (KeyValuePair<int, double> item in a[i])
				{
					num3 += item.Value * sol[item.Key];
				}
				num += num3 * num3;
				num2 += b[i] * b[i];
			}
			return Math.Sqrt(num) / Math.Max(1.0, Math.Sqrt(num2));
		}

		internal double gTIGP5kSYNH(double[] u, double[] v)
		{
			double num = 0.0;
			for (int i = 0; i < n; i++)
			{
				num += u[i] * v[i];
			}
			return num;
		}

		internal void g8TGPu0xHx0(int i)
		{
			int[] array = NK0GP1XoOOK[i];
			double[] array2 = E2OGP7UlS6y[i];
			double num = 0.0;
			for (int j = 0; j < array.Length; j++)
			{
				num += array2[j] * p[array[j]];
			}
			crpGPOaR1Xp[i] = num;
		}

		internal static bool AJPPhnI7PvFWu4cTn7Qx()
		{
			return KgByeLI7Z1oUNJuc4t2t == null;
		}
	}

	private static readonly object DGVN8oQXkBo;

	private static AjlcErGP6loYbMQHGITL? zuhN8kjiW7X;

	private static object pZTb6E6FtuhnBfaAubwF;

	private static ulong ATsN8am2DuF(object object_2)
	{
		int num = ((Array)object_2).Length;
		ulong num2 = (ulong)(-3750763034362895579L ^ num);
		long num3 = 0L;
		int num4 = Math.Max(1, num / 256);
		for (int i = 0; i < num; i++)
		{
			Dictionary<int, double> dictionary = (Dictionary<int, double>)((object[])object_2)[i];
			num3 += dictionary.Count;
			if (i % num4 != 0 && i != num - 1)
			{
				continue;
			}
			num2 = (num2 ^ (ulong)dictionary.Count) * 1099511628211L;
			foreach (KeyValuePair<int, double> item in dictionary)
			{
				ulong num5 = (ulong)BitConverter.DoubleToInt64Bits(Math.Round(item.Value, 9));
				num2 ^= (ulong)((long)num5 + -7046029254386353131L + item.Key);
				num2 *= 1099511628211L;
			}
		}
		return num2 ^ (ulong)(num3 * 5871781006564002453L);
	}

	private static int[] XT3N8K0NO5B(int[][] int_0)
	{
		int num = int_0.Length;
		bool[] array = new bool[num];
		List<int> list = new List<int>(num);
		Queue<int> queue = new Queue<int>();
		for (int i = 0; i < num; i++)
		{
			if (array[i])
			{
				continue;
			}
			int num2 = i;
			int num3 = int_0[i].Length;
			for (int j = i + 1; j < num; j++)
			{
				if (!array[j] && int_0[j].Length < num3)
				{
					num3 = int_0[j].Length;
					num2 = j;
				}
			}
			array[num2] = true;
			queue.Enqueue(num2);
			while (queue.Count > 0)
			{
				int num4 = queue.Dequeue();
				list.Add(num4);
				int[] array2 = int_0[num4];
				List<int> list2 = new List<int>(array2.Length);
				foreach (int num5 in array2)
				{
					if (num5 != num4 && !array[num5])
					{
						array[num5] = true;
						list2.Add(num5);
					}
				}
				list2.Sort((int a, int b) => int_0[a].Length.CompareTo(int_0[b].Length));
				for (int num6 = 0; num6 < list2.Count; num6++)
				{
					queue.Enqueue(list2[num6]);
				}
			}
		}
		list.Reverse();
		return list.ToArray();
	}

	private static AjlcErGP6loYbMQHGITL? H4QN8ESeJpc(int[][] int_0, object object_2, ulong ulong_0)
	{
		int num = int_0.Length;
		int[] array = XT3N8K0NO5B(int_0);
		int[] array2 = new int[num];
		for (int i = 0; i < num; i++)
		{
			array2[array[i]] = i;
		}
		int[] array3 = new int[num];
		long num2 = 0L;
		for (int j = 0; j < num; j++)
		{
			int num3 = array[j];
			int[] array4 = int_0[num3];
			int num4 = j;
			for (int k = 0; k < array4.Length; k++)
			{
				int num5 = array2[array4[k]];
				if (num5 < num4)
				{
					num4 = num5;
				}
			}
			array3[j] = num4;
			num2 += j - num4;
			if (num2 > 35000000L)
			{
				return null;
			}
		}
		double[][] array5 = new double[num][];
		double[] array6 = new double[num];
		for (int l = 0; l < num; l++)
		{
			int num6 = array3[l];
			int num7 = l - num6;
			array5[l] = ((num7 <= 0) ? Array.Empty<double>() : new double[num7]);
			array6[l] = 1.0;
			int num8 = array[l];
			int[] array7 = int_0[num8];
			double[] array8 = (double[])((object[])object_2)[num8];
			for (int m = 0; m < array7.Length; m++)
			{
				int num9 = array2[array7[m]];
				if (num9 >= l)
				{
					if (num9 == l)
					{
						array6[l] = array8[m];
					}
				}
				else
				{
					array5[l][num9 - num6] = array8[m];
				}
			}
		}
		for (int n = 0; n < num; n++)
		{
			double[] array9 = array5[n];
			int num10 = array3[n];
			for (int num11 = num10; num11 < n; num11++)
			{
				double[] array10 = array5[num11];
				int num12 = array3[num11];
				int num13 = ((num10 <= num12) ? num12 : num10);
				int num14 = num11 - num13;
				double num15 = array9[num11 - num10];
				if (num14 > 0)
				{
					int num16 = num13 - num10;
					int num17 = num13 - num12;
					for (int num18 = 0; num18 < num14; num18++)
					{
						num15 -= array9[num16 + num18] * array10[num17 + num18];
					}
				}
				array9[num11 - num10] = num15;
			}
			double num19 = array6[n];
			for (int num20 = num10; num20 < n; num20++)
			{
				double num21 = array9[num20 - num10];
				num19 -= num21 * (array9[num20 - num10] = num21 / array6[num20]);
			}
			if (double.IsNaN(num19) || double.IsInfinity(num19) || !(num19 > 1E-13))
			{
				return null;
			}
			array6[n] = num19;
		}
		return new AjlcErGP6loYbMQHGITL
		{
			N = num,
			uUCGPXOwYNS = ulong_0,
			Jm3GP0IRlYE = array,
			PQZGP2ghN9o = array3,
			y02GPfUjIdl = array5,
			Ip1GPItrUWZ = array6
		};
	}

	public static double[] qEYN84IeKsK(object object_2, double[] double_0, out double double_1)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals57 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals57.b = double_0;
		CS_0024_003C_003E8__locals57.a = (Dictionary<int, double>[])object_2;
		CS_0024_003C_003E8__locals57.n = CS_0024_003C_003E8__locals57.b.Length;
		double_1 = 0.0;
		if (CS_0024_003C_003E8__locals57.n != 0)
		{
			double[] array = new double[CS_0024_003C_003E8__locals57.n];
			for (int i = 0; i < CS_0024_003C_003E8__locals57.n; i++)
			{
				if (CS_0024_003C_003E8__locals57.a[i].TryGetValue(i, out var value) && value > 0.0)
				{
					array[i] = Math.Sqrt(value);
					continue;
				}
				throw new InvalidOperationException("Ma trận có bậc tự do mất ổn định (độ cứng đường chéo <= 0).");
			}
			double[] array2 = new double[CS_0024_003C_003E8__locals57.n];
			for (int j = 0; j < CS_0024_003C_003E8__locals57.n; j++)
			{
				array2[j] = CS_0024_003C_003E8__locals57.b[j] / array[j];
			}
			ulong num = ATsN8am2DuF(CS_0024_003C_003E8__locals57.a);
			AjlcErGP6loYbMQHGITL ajlcErGP6loYbMQHGITL = null;
			lock (DGVN8oQXkBo)
			{
				if (zuhN8kjiW7X != null && zuhN8kjiW7X.N == CS_0024_003C_003E8__locals57.n && zuhN8kjiW7X.uUCGPXOwYNS == num)
				{
					ajlcErGP6loYbMQHGITL = zuhN8kjiW7X;
				}
			}
			if (ajlcErGP6loYbMQHGITL != null)
			{
				double[] array3 = ajlcErGP6loYbMQHGITL.WwxGPrerWrP(array2);
				for (int k = 0; k < CS_0024_003C_003E8__locals57.n; k++)
				{
					array3[k] /= array[k];
				}
				double num2 = CS_0024_003C_003E8__locals57.MgoGP8svJ9H(array3);
				if (!double.IsNaN(num2) && num2 <= 1E-07)
				{
					double_1 = num2;
					return array3;
				}
			}
			CS_0024_003C_003E8__locals57.NK0GP1XoOOK = new int[CS_0024_003C_003E8__locals57.n][];
			CS_0024_003C_003E8__locals57.E2OGP7UlS6y = new double[CS_0024_003C_003E8__locals57.n][];
			for (int l = 0; l < CS_0024_003C_003E8__locals57.n; l++)
			{
				Dictionary<int, double> obj = CS_0024_003C_003E8__locals57.a[l];
				int count = obj.Count;
				int[] array4 = new int[count];
				double[] array5 = new double[count];
				int num3 = 0;
				foreach (KeyValuePair<int, double> item in obj)
				{
					array4[num3] = item.Key;
					array5[num3] = item.Value / (array[l] * array[item.Key]);
					num3++;
				}
				CS_0024_003C_003E8__locals57.NK0GP1XoOOK[l] = array4;
				CS_0024_003C_003E8__locals57.E2OGP7UlS6y[l] = array5;
			}
			double[] array6 = null;
			AjlcErGP6loYbMQHGITL ajlcErGP6loYbMQHGITL2 = H4QN8ESeJpc(CS_0024_003C_003E8__locals57.NK0GP1XoOOK, CS_0024_003C_003E8__locals57.E2OGP7UlS6y, num);
			if (ajlcErGP6loYbMQHGITL2 != null)
			{
				double[] array7 = ajlcErGP6loYbMQHGITL2.WwxGPrerWrP(array2);
				for (int m = 0; m < CS_0024_003C_003E8__locals57.n; m++)
				{
					array7[m] /= array[m];
				}
				double num4 = CS_0024_003C_003E8__locals57.MgoGP8svJ9H(array7);
				if (!double.IsNaN(num4) && num4 <= 1E-05)
				{
					lock (DGVN8oQXkBo)
					{
						zuhN8kjiW7X = ajlcErGP6loYbMQHGITL2;
					}
					double_1 = num4;
					return array7;
				}
			}
			array6 = new double[CS_0024_003C_003E8__locals57.n];
			double[] array8 = (double[])array2.Clone();
			CS_0024_003C_003E8__locals57.p = (double[])array8.Clone();
			double num5 = CS_0024_003C_003E8__locals57.gTIGP5kSYNH(array8, array8);
			double num6 = Math.Sqrt(CS_0024_003C_003E8__locals57.gTIGP5kSYNH(array2, array2));
			bool flag = num6 < 1E-16;
			int num7 = Math.Max(2000, Math.Min(20000, CS_0024_003C_003E8__locals57.n * 2));
			CS_0024_003C_003E8__locals57.crpGPOaR1Xp = new double[CS_0024_003C_003E8__locals57.n];
			int num8 = 0;
			while (true)
			{
				if (!flag && num8 < num7)
				{
					if (CS_0024_003C_003E8__locals57.n < 1000)
					{
						for (int n = 0; n < CS_0024_003C_003E8__locals57.n; n++)
						{
							int[] array9 = CS_0024_003C_003E8__locals57.NK0GP1XoOOK[n];
							double[] array10 = CS_0024_003C_003E8__locals57.E2OGP7UlS6y[n];
							double num9 = 0.0;
							for (int num10 = 0; num10 < array9.Length; num10++)
							{
								num9 += array10[num10] * CS_0024_003C_003E8__locals57.p[array9[num10]];
							}
							CS_0024_003C_003E8__locals57.crpGPOaR1Xp[n] = num9;
						}
					}
					else
					{
						Parallel.For(0, CS_0024_003C_003E8__locals57.n, (int num18) =>
						{
							int[] array11 = CS_0024_003C_003E8__locals57.NK0GP1XoOOK[num18];
							double[] array12 = CS_0024_003C_003E8__locals57.E2OGP7UlS6y[num18];
							double num19 = 0.0;
							for (int num20 = 0; num20 < array11.Length; num20++)
							{
								num19 += array12[num20] * CS_0024_003C_003E8__locals57.p[array11[num20]];
							}
							CS_0024_003C_003E8__locals57.crpGPOaR1Xp[num18] = num19;
						});
					}
					double num11 = CS_0024_003C_003E8__locals57.gTIGP5kSYNH(CS_0024_003C_003E8__locals57.p, CS_0024_003C_003E8__locals57.crpGPOaR1Xp);
					if (!(num11 > 0.0))
					{
						break;
					}
					double num12 = num5 / num11;
					for (int num13 = 0; num13 < CS_0024_003C_003E8__locals57.n; num13++)
					{
						array6[num13] += num12 * CS_0024_003C_003E8__locals57.p[num13];
						array8[num13] -= num12 * CS_0024_003C_003E8__locals57.crpGPOaR1Xp[num13];
					}
					double num14 = CS_0024_003C_003E8__locals57.gTIGP5kSYNH(array8, array8);
					if (Math.Sqrt(num14) > num6 * 1E-10 && Math.Sqrt(num14) >= 1E-12)
					{
						double num15 = num14 / num5;
						for (int num16 = 0; num16 < CS_0024_003C_003E8__locals57.n; num16++)
						{
							CS_0024_003C_003E8__locals57.p[num16] = array8[num16] + num15 * CS_0024_003C_003E8__locals57.p[num16];
						}
						num5 = num14;
						num8++;
						continue;
					}
					flag = true;
				}
				if (!flag)
				{
					throw new InvalidOperationException("FEM không hội tụ. Kiểm tra liên kết, độ cứng và kích thước lưới.");
				}
				for (int num17 = 0; num17 < CS_0024_003C_003E8__locals57.n; num17++)
				{
					array6[num17] /= array[num17];
				}
				double_1 = CS_0024_003C_003E8__locals57.MgoGP8svJ9H(array6);
				if (!double.IsNaN(double_1) && !(double_1 > 1E-05))
				{
					return array6;
				}
				throw new InvalidOperationException($"Sai số cân bằng phương trình FEM vượt giới hạn: {double_1:E2}.");
			}
			throw new InvalidOperationException("Hệ FEM mất ổn định hoặc ma trận không xác định dương.");
		}
		return Array.Empty<double>();
	}

	static SparseMatrixSolver()
	{
		DGVN8oQXkBo = new object();
	}

	internal static bool agYtS56FzNYyJBpsRDDk()
	{
		return pZTb6E6FtuhnBfaAubwF == null;
	}
}
