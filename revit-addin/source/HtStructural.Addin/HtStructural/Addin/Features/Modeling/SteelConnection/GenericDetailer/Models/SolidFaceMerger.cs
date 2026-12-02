using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Geometry;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public static class SolidFaceMerger
{
	public sealed class lqenSnJNLLBDw6VWfrCa
	{
		[CompilerGenerated]
		private readonly List<List<V3>> lc3JNCTNH50 = new List<List<V3>>();

		private static object cwwBdT2ERIoaYoVZP3pv;

		public List<List<V3>> Loops
		{
			[CompilerGenerated]
			get
			{
				return lc3JNCTNH50;
			}
		}

		internal static bool Qoy0MI2EJJmKMEJk12yA()
		{
			return cwwBdT2ERIoaYoVZP3pv == null;
		}
	}

	private sealed class ajBLOlJNissGGLeIVrZx
	{
		public List<long> kH6JNeDut2r;

		public double Nx;

		public double Ny;

		public double Nz;

		public double D;

		internal static object sMGmid2EbwKrSrmqG8c8;

		internal static bool TG0Rdl2EvnxtEo9iJe43()
		{
			return sMGmid2EbwKrSrmqG8c8 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public double zIqJNNFO8ye;

		public Dictionary<(long, long, long), List<long>> O7aJNcikZT8;

		public List<V3> AOSJNTk3sqP;

		public int[] qOEJN3tiDF5;

		public HashSet<(long, long)> zAhJNZJVQiQ;

		public Func<long, V3> qwXJNPpgcCk;

		public Func<long, V3> Da7JNRhuLix;

		public Func<long, V3> UVeJNJTFtEe;

		internal static _003C_003Ec__DisplayClass7_0 bShNfS2EQRF5sbh4DnRT;

		internal long B2uJNl3RUY7(V3 p)
		{
			long num = (long)Math.Floor(p.X / zIqJNNFO8ye);
			long num2 = (long)Math.Floor(p.Y / zIqJNNFO8ye);
			long num3 = (long)Math.Floor(p.Z / zIqJNNFO8ye);
			long num4 = -1L;
			double num5 = zIqJNNFO8ye * zIqJNNFO8ye;
			for (long num6 = num - 1L; num6 <= num + 1L; num6++)
			{
				for (long num7 = num2 - 1L; num7 <= num2 + 1L; num7++)
				{
					for (long num8 = num3 - 1L; num8 <= num3 + 1L; num8++)
					{
						if (!O7aJNcikZT8.TryGetValue((num6, num7, num8), out var value))
						{
							continue;
						}
						foreach (long item in value)
						{
							V3 v = AOSJNTk3sqP[(int)item];
							double num9 = (v.X - p.X) * (v.X - p.X) + (v.Y - p.Y) * (v.Y - p.Y) + (v.Z - p.Z) * (v.Z - p.Z);
							if (num9 < num5)
							{
								num5 = num9;
								num4 = item;
							}
						}
					}
				}
			}
			if (num4 < 0L)
			{
				long num10 = AOSJNTk3sqP.Count;
				AOSJNTk3sqP.Add(p);
				if (!O7aJNcikZT8.TryGetValue((num, num2, num3), out var value2))
				{
					value2 = (O7aJNcikZT8[(num, num2, num3)] = new List<long>());
				}
				value2.Add(num10);
				return num10;
			}
			return num4;
		}

		internal V3 MwmJNMYtO9q(long k)
		{
			return AOSJNTk3sqP[(int)k];
		}

		internal int dnWJN9TOJam(int i)
		{
			while (qOEJN3tiDF5[i] != i)
			{
				qOEJN3tiDF5[i] = qOEJN3tiDF5[qOEJN3tiDF5[i]];
				i = qOEJN3tiDF5[i];
			}
			return i;
		}

		internal bool Re8JNxbIZ2Y((long, long) e)
		{
			return !zAhJNZJVQiQ.Contains((e.Item2, e.Item1));
		}

		internal V3 nbKJNmku54u(long k)
		{
			return AOSJNTk3sqP[(int)k];
		}

		internal V3 sG0JNjPuAVI(long k)
		{
			return AOSJNTk3sqP[(int)k];
		}

		internal static bool i62Cu22E6A720ObktJYN()
		{
			return bShNfS2EQRF5sbh4DnRT == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_1
	{
		public double SRfJNbwH1u0;

		public double h84JNvi6p1E;

		public double VV1JNBoRR7J;

		public double tZwJNGNYaeZ;

		public double SOFJNhiutmf;

		public double R4AJNwGVuSa;

		public _003C_003Ec__DisplayClass7_0 QtyJNQDCnIc;

		internal static _003C_003Ec__DisplayClass7_1 mnfmaS2EXuNtAkrMuilw;

		internal (double, double) tZxJNDdKUuA(long k)
		{
			V3 v = QtyJNQDCnIc.AOSJNTk3sqP[(int)k];
			return (v.X * SRfJNbwH1u0 + v.Y * h84JNvi6p1E + v.Z * VV1JNBoRR7J, v.X * tZwJNGNYaeZ + v.Y * SOFJNhiutmf + v.Z * R4AJNwGVuSa);
		}

		internal static bool DjO4MH2E05TPOQoA2cxC()
		{
			return mnfmaS2EXuNtAkrMuilw == null;
		}
	}

	private const double Weld = 1.0;

	internal static object wETgBBQPi0Kfpqn3etXV;

	public static List<lqenSnJNLLBDw6VWfrCa> Merge(PartSolid solid)
	{
		int unmerged;
		return Merge(solid, out unmerged);
	}

	public static List<lqenSnJNLLBDw6VWfrCa> Merge(PartSolid solid, out int unmerged)
	{
		return Merge(solid, 1.0, out unmerged);
	}

	public static List<lqenSnJNLLBDw6VWfrCa> Merge(PartSolid solid, double weld, out int unmerged)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals63 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals63.zIqJNNFO8ye = weld;
		unmerged = 0;
		List<lqenSnJNLLBDw6VWfrCa> list = new List<lqenSnJNLLBDw6VWfrCa>();
		if (solid == null || solid.Faces.Count == 0)
		{
			return list;
		}
		CS_0024_003C_003E8__locals63.O7aJNcikZT8 = new Dictionary<(long, long, long), List<long>>();
		CS_0024_003C_003E8__locals63.AOSJNTk3sqP = new List<V3>();
		List<List<long>> list2 = new List<List<long>>();
		foreach (SolidFace face in solid.Faces)
		{
			List<long> list3 = new List<long>();
			foreach (V3 vertex in face.Vertices)
			{
				long num = CS_0024_003C_003E8__locals63.B2uJNl3RUY7(vertex);
				if (list3.Count == 0 || list3[list3.Count - 1] != num)
				{
					list3.Add(num);
				}
			}
			while (list3.Count > 1 && list3[0] == list3[list3.Count - 1])
			{
				list3.RemoveAt(list3.Count - 1);
			}
			if (list3.Count >= 3)
			{
				list2.Add(list3);
			}
		}
		long[] array = list2.SelectMany((List<long> k) => k).Distinct().ToArray();
		for (int num2 = 0; num2 < list2.Count; num2++)
		{
			List<long> list4 = list2[num2];
			List<long> list5 = new List<long>(list4.Count + 4);
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				long num4 = list4[num3];
				long num5 = list4[(num3 + 1) % list4.Count];
				list5.Add(num4);
				V3 v = CS_0024_003C_003E8__locals63.AOSJNTk3sqP[(int)num4];
				V3 v2 = CS_0024_003C_003E8__locals63.AOSJNTk3sqP[(int)num5];
				double num6 = v2.X - v.X;
				double num7 = v2.Y - v.Y;
				double num8 = v2.Z - v.Z;
				double num9 = num6 * num6 + num7 * num7 + num8 * num8;
				if (!(num9 >= 1E-06))
				{
					continue;
				}
				List<(double, long)> list6 = null;
				long[] array2 = array;
				foreach (long num11 in array2)
				{
					if (num11 == num4 || num11 == num5)
					{
						continue;
					}
					V3 v3 = CS_0024_003C_003E8__locals63.AOSJNTk3sqP[(int)num11];
					double num12 = ((v3.X - v.X) * num6 + (v3.Y - v.Y) * num7 + (v3.Z - v.Z) * num8) / num9;
					if (!(num12 <= 1E-06) && !(num12 >= 0.999999))
					{
						double num13 = v.X + num6 * num12 - v3.X;
						double num14 = v.Y + num7 * num12 - v3.Y;
						double num15 = v.Z + num8 * num12 - v3.Z;
						if (!(num13 * num13 + num14 * num14 + num15 * num15 > 0.09))
						{
							(list6 ?? (list6 = new List<(double, long)>())).Add((num12, num11));
						}
					}
				}
				if (list6 != null)
				{
					list5.AddRange(list6.OrderBy(((double t, long k) m) => m.t).Select(((double t, long k) m) => m.k));
				}
			}
			list2[num2] = list5;
		}
		List<ajBLOlJNissGGLeIVrZx> list7 = new List<ajBLOlJNissGGLeIVrZx>();
		foreach (List<long> item2 in list2)
		{
			NkqeEtvyEaG(item2.Select((long k) => CS_0024_003C_003E8__locals63.AOSJNTk3sqP[(int)k]).ToList(), out var double_, out var double_2, out var double_3, out var double_4);
			if (!(double_4 < 0.5))
			{
				V3 v4 = CS_0024_003C_003E8__locals63.AOSJNTk3sqP[(int)item2[0]];
				list7.Add(new ajBLOlJNissGGLeIVrZx
				{
					kH6JNeDut2r = item2,
					Nx = double_,
					Ny = double_2,
					Nz = double_3,
					D = double_ * v4.X + double_2 * v4.Y + double_3 * v4.Z
				});
			}
		}
		int count = list7.Count;
		CS_0024_003C_003E8__locals63.qOEJN3tiDF5 = Enumerable.Range(0, count).ToArray();
		Dictionary<(long, long), List<int>> dictionary = new Dictionary<(long, long), List<int>>();
		for (int num16 = 0; num16 < count; num16++)
		{
			List<long> kH6JNeDut2r = list7[num16].kH6JNeDut2r;
			for (int num17 = 0; num17 < kH6JNeDut2r.Count; num17++)
			{
				long num18 = kH6JNeDut2r[num17];
				long num19 = kH6JNeDut2r[(num17 + 1) % kH6JNeDut2r.Count];
				(long, long) key = ((num18 >= num19) ? (num19, num18) : (num18, num19));
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = new List<int>());
				}
				value.Add(num16);
			}
		}
		foreach (List<int> value6 in dictionary.Values)
		{
			for (int num20 = 0; num20 < value6.Count; num20++)
			{
				for (int num21 = num20 + 1; num21 < value6.Count; num21++)
				{
					ajBLOlJNissGGLeIVrZx ajBLOlJNissGGLeIVrZx2 = list7[value6[num20]];
					ajBLOlJNissGGLeIVrZx ajBLOlJNissGGLeIVrZx3 = list7[value6[num21]];
					if (!(ajBLOlJNissGGLeIVrZx2.Nx * ajBLOlJNissGGLeIVrZx3.Nx + ajBLOlJNissGGLeIVrZx2.Ny * ajBLOlJNissGGLeIVrZx3.Ny + ajBLOlJNissGGLeIVrZx2.Nz * ajBLOlJNissGGLeIVrZx3.Nz <= 0.9999) && Math.Abs(ajBLOlJNissGGLeIVrZx2.D - ajBLOlJNissGGLeIVrZx3.D) < 0.5)
					{
						CS_0024_003C_003E8__locals63.qOEJN3tiDF5[CS_0024_003C_003E8__locals63.dnWJN9TOJam(value6[num20])] = CS_0024_003C_003E8__locals63.dnWJN9TOJam(value6[num21]);
					}
				}
			}
		}
		List<(List<List<long>>, ajBLOlJNissGGLeIVrZx)> list9 = new List<(List<List<long>>, ajBLOlJNissGGLeIVrZx)>();
		foreach (IGrouping<int, int> item3 in Enumerable.Range(0, count).GroupBy((int i) =>
		{
			while (CS_0024_003C_003E8__locals63.qOEJN3tiDF5[i] != i)
			{
				CS_0024_003C_003E8__locals63.qOEJN3tiDF5[i] = CS_0024_003C_003E8__locals63.qOEJN3tiDF5[CS_0024_003C_003E8__locals63.qOEJN3tiDF5[i]];
				i = CS_0024_003C_003E8__locals63.qOEJN3tiDF5[i];
			}
			return i;
		}))
		{
			List<int> list10 = item3.ToList();
			if (list10.Count != 1)
			{
				Dictionary<(long, long), int> dictionary2 = new Dictionary<(long, long), int>();
				foreach (int item4 in list10)
				{
					List<long> kH6JNeDut2r2 = list7[item4].kH6JNeDut2r;
					for (int num22 = 0; num22 < kH6JNeDut2r2.Count; num22++)
					{
						(long, long) key2 = (kH6JNeDut2r2[num22], kH6JNeDut2r2[(num22 + 1) % kH6JNeDut2r2.Count]);
						dictionary2[key2] = ((!dictionary2.TryGetValue(key2, out var value2)) ? 1 : (value2 + 1));
					}
				}
				List<(long, long)> list11 = new List<(long, long)>();
				foreach (KeyValuePair<(long, long), int> item5 in dictionary2)
				{
					int num23 = (dictionary2.TryGetValue((item5.Key.Item2, item5.Key.Item1), out var value3) ? value3 : 0);
					for (int num24 = 0; num24 < item5.Value - num23; num24++)
					{
						list11.Add(item5.Key);
					}
				}
				List<List<long>> list12 = Chain(list11);
				if (list12 != null)
				{
					list9.Add((list12, list7[list10[0]]));
					continue;
				}
				unmerged++;
				foreach (int item6 in list10)
				{
					list9.Add((new List<List<long>> { list7[item6].kH6JNeDut2r }, list7[item6]));
				}
			}
			else
			{
				list9.Add((new List<List<long>> { list7[list10[0]].kH6JNeDut2r }, list7[list10[0]]));
			}
		}
		CS_0024_003C_003E8__locals63.zAhJNZJVQiQ = new HashSet<(long, long)>();
		foreach (var item7 in list9)
		{
			foreach (List<long> item8 in item7.Item1)
			{
				for (int num25 = 0; num25 < item8.Count; num25++)
				{
					CS_0024_003C_003E8__locals63.zAhJNZJVQiQ.Add((item8[num25], item8[(num25 + 1) % item8.Count]));
				}
			}
		}
		List<(long, long)> list13 = CS_0024_003C_003E8__locals63.zAhJNZJVQiQ.Where(((long, long) e) => !CS_0024_003C_003E8__locals63.zAhJNZJVQiQ.Contains((e.Item2, e.Item1))).ToList();
		foreach (var item9 in list9)
		{
			_003C_003Ec__DisplayClass7_1 CS_0024_003C_003E8__locals52 = new _003C_003Ec__DisplayClass7_1();
			CS_0024_003C_003E8__locals52.QtyJNQDCnIc = CS_0024_003C_003E8__locals63;
			ajBLOlJNissGGLeIVrZx item = item9.Item2;
			hDveEzm29x9(item, out CS_0024_003C_003E8__locals52.SRfJNbwH1u0, out CS_0024_003C_003E8__locals52.h84JNvi6p1E, out CS_0024_003C_003E8__locals52.VV1JNBoRR7J, out CS_0024_003C_003E8__locals52.tZwJNGNYaeZ, out CS_0024_003C_003E8__locals52.SOFJNhiutmf, out CS_0024_003C_003E8__locals52.R4AJNwGVuSa);
			List<List<long>> list14 = new List<List<long>>();
			List<List<long>> list15 = new List<List<long>>();
			foreach (List<long> item10 in item9.Item1)
			{
				((imge4nrx1xZ(item10.Select((long k) =>
				{
					V3 v5 = CS_0024_003C_003E8__locals52.QtyJNQDCnIc.AOSJNTk3sqP[(int)k];
					return (v5.X * CS_0024_003C_003E8__locals52.SRfJNbwH1u0 + v5.Y * CS_0024_003C_003E8__locals52.h84JNvi6p1E + v5.Z * CS_0024_003C_003E8__locals52.VV1JNBoRR7J, v5.X * CS_0024_003C_003E8__locals52.tZwJNGNYaeZ + v5.Y * CS_0024_003C_003E8__locals52.SOFJNhiutmf + v5.Z * CS_0024_003C_003E8__locals52.R4AJNwGVuSa);
				}).ToList()) <= 0.0) ? list15 : list14).Add(item10);
			}
			if (list14.Count == 0)
			{
				continue;
			}
			if (list13.Count > 0 && list15.Count == 0)
			{
				HashSet<(long, long)> hashSet = new HashSet<(long, long)>();
				foreach (List<long> item11 in item9.Item1)
				{
					for (int num26 = 0; num26 < item11.Count; num26++)
					{
						hashSet.Add((item11[num26], item11[(num26 + 1) % item11.Count]));
					}
				}
				List<(long, long)> list16 = new List<(long, long)>();
				foreach (var (num27, num28) in list13)
				{
					if (!hashSet.Contains((num27, num28)) && gu0e4VidsnA(CS_0024_003C_003E8__locals52.QtyJNQDCnIc.AOSJNTk3sqP[(int)num27], item) && gu0e4VidsnA(CS_0024_003C_003E8__locals52.QtyJNQDCnIc.AOSJNTk3sqP[(int)num28], item))
					{
						list16.Add((num28, num27));
					}
				}
				if (list16.Count >= 3)
				{
					List<List<long>> list17 = Chain(list16);
					if (list17 != null)
					{
						foreach (List<long> item12 in list17)
						{
							_003C_003Ec__DisplayClass7_1 zV4JNXf4ZAI = CS_0024_003C_003E8__locals52;
							List<(double, double)> M90JNrNf9wP = item12.Select((long k) =>
							{
								V3 v5 = zV4JNXf4ZAI.QtyJNQDCnIc.AOSJNTk3sqP[(int)k];
								return (v5.X * zV4JNXf4ZAI.SRfJNbwH1u0 + v5.Y * zV4JNXf4ZAI.h84JNvi6p1E + v5.Z * zV4JNXf4ZAI.VV1JNBoRR7J, v5.X * zV4JNXf4ZAI.tZwJNGNYaeZ + v5.Y * zV4JNXf4ZAI.SOFJNhiutmf + v5.Z * zV4JNXf4ZAI.R4AJNwGVuSa);
							}).ToList();
							if (imge4nrx1xZ(M90JNrNf9wP) < 0.0 && list14.Any((List<long> o) => Auoe4H6PNvn(o.Select((long k) =>
							{
								V3 v5 = zV4JNXf4ZAI.QtyJNQDCnIc.AOSJNTk3sqP[(int)k];
								return (v5.X * zV4JNXf4ZAI.SRfJNbwH1u0 + v5.Y * zV4JNXf4ZAI.h84JNvi6p1E + v5.Z * zV4JNXf4ZAI.VV1JNBoRR7J, v5.X * zV4JNXf4ZAI.tZwJNGNYaeZ + v5.Y * zV4JNXf4ZAI.SOFJNhiutmf + v5.Z * zV4JNXf4ZAI.R4AJNwGVuSa);
							}).ToList(), YJHe4s0kDgE(M90JNrNf9wP))))
							{
								list15.Add(item12);
							}
						}
					}
				}
			}
			foreach (List<long> item13 in list14)
			{
				lqenSnJNLLBDw6VWfrCa lqenSnJNLLBDw6VWfrCa2 = new lqenSnJNLLBDw6VWfrCa();
				lqenSnJNLLBDw6VWfrCa2.Loops.Add(item13.Select((long k) => CS_0024_003C_003E8__locals52.QtyJNQDCnIc.AOSJNTk3sqP[(int)k]).ToList());
				List<(double, double)> list_ = item13.Select((long k) =>
				{
					V3 v5 = CS_0024_003C_003E8__locals52.QtyJNQDCnIc.AOSJNTk3sqP[(int)k];
					return (v5.X * CS_0024_003C_003E8__locals52.SRfJNbwH1u0 + v5.Y * CS_0024_003C_003E8__locals52.h84JNvi6p1E + v5.Z * CS_0024_003C_003E8__locals52.VV1JNBoRR7J, v5.X * CS_0024_003C_003E8__locals52.tZwJNGNYaeZ + v5.Y * CS_0024_003C_003E8__locals52.SOFJNhiutmf + v5.Z * CS_0024_003C_003E8__locals52.R4AJNwGVuSa);
				}).ToList();
				foreach (List<long> item14 in list15)
				{
					if (list14.Count <= 1 || Auoe4H6PNvn(list_, CS_0024_003C_003E8__locals52.tZxJNDdKUuA(item14[0])))
					{
						lqenSnJNLLBDw6VWfrCa2.Loops.Add(item14.Select((long k) => CS_0024_003C_003E8__locals52.QtyJNQDCnIc.AOSJNTk3sqP[(int)k]).ToList());
					}
				}
				list.Add(lqenSnJNLLBDw6VWfrCa2);
			}
		}
		lRweEdNOFvI(list, (V3 p) =>
		{
			long num29 = (long)Math.Floor(p.X / CS_0024_003C_003E8__locals63.zIqJNNFO8ye);
			long num30 = (long)Math.Floor(p.Y / CS_0024_003C_003E8__locals63.zIqJNNFO8ye);
			long num31 = (long)Math.Floor(p.Z / CS_0024_003C_003E8__locals63.zIqJNNFO8ye);
			long num32 = -1L;
			double num33 = CS_0024_003C_003E8__locals63.zIqJNNFO8ye * CS_0024_003C_003E8__locals63.zIqJNNFO8ye;
			for (long num34 = num29 - 1L; num34 <= num29 + 1L; num34++)
			{
				for (long num35 = num30 - 1L; num35 <= num30 + 1L; num35++)
				{
					for (long num36 = num31 - 1L; num36 <= num31 + 1L; num36++)
					{
						if (CS_0024_003C_003E8__locals63.O7aJNcikZT8.TryGetValue((num34, num35, num36), out var value4))
						{
							foreach (long item15 in value4)
							{
								V3 v5 = CS_0024_003C_003E8__locals63.AOSJNTk3sqP[(int)item15];
								double num37 = (v5.X - p.X) * (v5.X - p.X) + (v5.Y - p.Y) * (v5.Y - p.Y) + (v5.Z - p.Z) * (v5.Z - p.Z);
								if (num37 < num33)
								{
									num33 = num37;
									num32 = item15;
								}
							}
						}
					}
				}
			}
			if (num32 < 0L)
			{
				long num38 = CS_0024_003C_003E8__locals63.AOSJNTk3sqP.Count;
				CS_0024_003C_003E8__locals63.AOSJNTk3sqP.Add(p);
				if (!CS_0024_003C_003E8__locals63.O7aJNcikZT8.TryGetValue((num29, num30, num31), out var value5))
				{
					value5 = (CS_0024_003C_003E8__locals63.O7aJNcikZT8[(num29, num30, num31)] = new List<long>());
				}
				value5.Add(num38);
				return num38;
			}
			return num32;
		}, CS_0024_003C_003E8__locals63.AOSJNTk3sqP);
		return cfveEYm5ITO(list);
	}

	private static List<lqenSnJNLLBDw6VWfrCa> cfveEYm5ITO(List<lqenSnJNLLBDw6VWfrCa> list_0)
	{
		List<lqenSnJNLLBDw6VWfrCa> list = new List<lqenSnJNLLBDw6VWfrCa>(list_0.Count);
		foreach (lqenSnJNLLBDw6VWfrCa item in list_0)
		{
			List<V3> list2 = item.Loops[0];
			NkqeEtvyEaG(list2, out var nx, out var ny, out var JCYJNfj6CAK, out var _);
			double d = item.Loops.SelectMany((List<V3> l) => l).Average((V3 q) => nx * q.X + ny * q.Y + JCYJNfj6CAK * q.Z);
			if (!(item.Loops.SelectMany((List<V3> l) => l).Max((V3 q) => Math.Abs(nx * q.X + ny * q.Y + JCYJNfj6CAK * q.Z - d)) > 0.005) || item.Loops.Count > 1 || list2.Count <= 3)
			{
				list.Add(item);
				continue;
			}
			List<int> list3 = PolygonTriangulator.t5TTJK2G8mA(new SolidFace(list2));
			if (list3 == null || list3.Count < 3)
			{
				list.Add(item);
				continue;
			}
			for (int num = 0; num + 2 < list3.Count; num += 3)
			{
				lqenSnJNLLBDw6VWfrCa lqenSnJNLLBDw6VWfrCa2 = new lqenSnJNLLBDw6VWfrCa();
				lqenSnJNLLBDw6VWfrCa2.Loops.Add(new List<V3>
				{
					list2[list3[num]],
					list2[list3[num + 1]],
					list2[list3[num + 2]]
				});
				list.Add(lqenSnJNLLBDw6VWfrCa2);
			}
		}
		return list;
	}

	private static void lRweEdNOFvI(List<lqenSnJNLLBDw6VWfrCa> list_0, Func<V3, long> func_0, List<V3> list_1)
	{
		HashSet<(long, long)> jhrJN5vp1C7 = new HashSet<(long, long)>();
		foreach (lqenSnJNLLBDw6VWfrCa item in list_0)
		{
			foreach (List<V3> loop in item.Loops)
			{
				List<long> list = loop.Select(func_0).ToList();
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i] != list[(i + 1) % list.Count])
					{
						jhrJN5vp1C7.Add((list[i], list[(i + 1) % list.Count]));
					}
				}
			}
		}
		List<(long, long)> list2 = (from e in jhrJN5vp1C7
			where !jhrJN5vp1C7.Contains((e.Item2, e.Item1))
			select (e.Item2, e.Item1)).ToList();
		if (list2.Count < 3)
		{
			return;
		}
		List<(List<long>, double, double, double, double, double)> R06JN124Vaa = new List<(List<long>, double, double, double, double, double)>();
		foreach (List<long> item2 in H6KeEpC4AAR(list2))
		{
			List<V3> list3 = item2.Select((long k) => list_1[(int)k]).ToList();
			NkqeEtvyEaG(list3, out var nx, out var ny, out var OYmJNEFBfCA, out var double_);
			if (!(double_ < 1.0))
			{
				double d = list3.Average((V3 q) => nx * q.X + ny * q.Y + OYmJNEFBfCA * q.Z);
				if (!list3.Any((V3 q) => Math.Abs(nx * q.X + ny * q.Y + OYmJNEFBfCA * q.Z - d) > 0.5))
				{
					R06JN124Vaa.Add((item2, nx, ny, OYmJNEFBfCA, d, double_));
				}
			}
		}
		bool[] array = new bool[R06JN124Vaa.Count];
		foreach (int item3 in from index in Enumerable.Range(0, R06JN124Vaa.Count)
			orderby R06JN124Vaa[index].Item6 descending
			select index)
		{
			if (array[item3])
			{
				continue;
			}
			array[item3] = true;
			(List<long>, double, double, double, double, double) tuple = R06JN124Vaa[item3];
			hDveEzm29x9(new ajBLOlJNissGGLeIVrZx
			{
				Nx = tuple.Item2,
				Ny = tuple.Item3,
				Nz = tuple.Item4,
				D = tuple.Item5
			}, out var LAMJNoWmyX6, out var TYvJNk1VaSa, out var gyaJNArKgya, out var s0YJNFQ5DCK, out var saqJNYI92EC, out var psCJNdw4y0V);
			List<(double, double)> list_2 = tuple.Item1.Select((long k) =>
			{
				V3 v = list_1[(int)k];
				return (v.X * LAMJNoWmyX6 + v.Y * TYvJNk1VaSa + v.Z * gyaJNArKgya, v.X * s0YJNFQ5DCK + v.Y * saqJNYI92EC + v.Z * psCJNdw4y0V);
			}).ToList();
			lqenSnJNLLBDw6VWfrCa lqenSnJNLLBDw6VWfrCa2 = new lqenSnJNLLBDw6VWfrCa();
			lqenSnJNLLBDw6VWfrCa2.Loops.Add(tuple.Item1.Select((long k) => list_1[(int)k]).ToList());
			for (int num = 0; num < R06JN124Vaa.Count; num++)
			{
				if (array[num])
				{
					continue;
				}
				(List<long>, double, double, double, double, double) tuple2 = R06JN124Vaa[num];
				if (!(tuple2.Item2 * tuple.Item2 + tuple2.Item3 * tuple.Item3 + tuple2.Item4 * tuple.Item4 > -0.999) && !(Math.Abs(tuple2.Item5 + tuple.Item5) > 5.0) && Auoe4H6PNvn(list_2, YJHe4s0kDgE(tuple2.Item1.Select((long k) =>
				{
					V3 v = list_1[(int)k];
					return (v.X * LAMJNoWmyX6 + v.Y * TYvJNk1VaSa + v.Z * gyaJNArKgya, v.X * s0YJNFQ5DCK + v.Y * saqJNYI92EC + v.Z * psCJNdw4y0V);
				}).ToList())))
				{
					array[num] = true;
					lqenSnJNLLBDw6VWfrCa2.Loops.Add(tuple2.Item1.Select((long k) => list_1[(int)k]).ToList());
				}
			}
			list_0.Add(lqenSnJNLLBDw6VWfrCa2);
		}
	}

	private static List<List<long>> H6KeEpC4AAR(List<(long, long)> list_0)
	{
		Dictionary<long, List<long>> dictionary = new Dictionary<long, List<long>>();
		foreach (var (key, item) in list_0)
		{
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new List<long>());
			}
			value.Add(item);
		}
		List<List<long>> list2 = new List<List<long>>();
		while (dictionary.Count > 0)
		{
			long num = dictionary.Keys.First();
			List<long> list3 = new List<long> { num };
			long key2 = num;
			bool flag = false;
			for (int i = 0; i <= list_0.Count; i++)
			{
				if (!dictionary.TryGetValue(key2, out var value2))
				{
					break;
				}
				if (value2.Count == 0)
				{
					break;
				}
				long num2 = value2[value2.Count - 1];
				value2.RemoveAt(value2.Count - 1);
				if (value2.Count == 0)
				{
					dictionary.Remove(key2);
				}
				if (num2 != num)
				{
					list3.Add(num2);
					key2 = num2;
					continue;
				}
				flag = true;
				break;
			}
			if (flag && list3.Count >= 3)
			{
				list2.Add(list3);
			}
		}
		return list2;
	}

	private static List<List<long>> Chain(List<(long, long)> edges)
	{
		Dictionary<long, List<long>> dictionary = new Dictionary<long, List<long>>();
		foreach (var (key, item) in edges)
		{
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new List<long>());
			}
			value.Add(item);
		}
		List<List<long>> list2 = new List<List<long>>();
		int num = edges.Count + 5;
		while (dictionary.Count > 0)
		{
			long num2 = dictionary.Keys.First();
			List<long> list3 = new List<long> { num2 };
			long key2 = num2;
			int num3 = 0;
			while (true)
			{
				if (!dictionary.TryGetValue(key2, out var value2) || value2.Count == 0)
				{
					return null;
				}
				long num4 = value2[value2.Count - 1];
				value2.RemoveAt(value2.Count - 1);
				if (value2.Count == 0)
				{
					dictionary.Remove(key2);
				}
				if (num4 == num2)
				{
					break;
				}
				list3.Add(num4);
				key2 = num4;
				if (++num3 > num)
				{
					return null;
				}
			}
			if (list3.Count >= 3)
			{
				list2.Add(list3);
			}
		}
		return list2;
	}

	private static void NkqeEtvyEaG(IList<V3> ilist_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double num = 0.0;
		double_2 = 0.0;
		double num2 = num;
		num = 0.0;
		double_1 = num2;
		double_0 = num;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			V3 v = ilist_0[i];
			V3 v2 = ilist_0[(i + 1) % ilist_0.Count];
			double_0 += (v.Y - v2.Y) * (v.Z + v2.Z);
			double_1 += (v.Z - v2.Z) * (v.X + v2.X);
			double_2 += (v.X - v2.X) * (v.Y + v2.Y);
		}
		double num3 = Math.Sqrt(double_0 * double_0 + double_1 * double_1 + double_2 * double_2);
		double_3 = num3 / 2.0;
		if (num3 >= 1E-12)
		{
			double_0 /= num3;
			double_1 /= num3;
			double_2 /= num3;
		}
	}

	private static void hDveEzm29x9(object object_1, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double num = ((Math.Abs(((ajBLOlJNissGGLeIVrZx)object_1).Nx) >= 0.9) ? 0.0 : 1.0);
		double num2 = ((num <= 0.0) ? 1.0 : 0.0);
		double num3 = 0.0;
		double_0 = num2 * ((ajBLOlJNissGGLeIVrZx)object_1).Nz - num3 * ((ajBLOlJNissGGLeIVrZx)object_1).Ny;
		double_1 = num3 * ((ajBLOlJNissGGLeIVrZx)object_1).Nx - num * ((ajBLOlJNissGGLeIVrZx)object_1).Nz;
		double_2 = num * ((ajBLOlJNissGGLeIVrZx)object_1).Ny - num2 * ((ajBLOlJNissGGLeIVrZx)object_1).Nx;
		double num4 = Math.Sqrt(double_0 * double_0 + double_1 * double_1 + double_2 * double_2);
		double_0 /= num4;
		double_1 /= num4;
		double_2 /= num4;
		double_3 = ((ajBLOlJNissGGLeIVrZx)object_1).Ny * double_2 - ((ajBLOlJNissGGLeIVrZx)object_1).Nz * double_1;
		double_4 = ((ajBLOlJNissGGLeIVrZx)object_1).Nz * double_0 - ((ajBLOlJNissGGLeIVrZx)object_1).Nx * double_2;
		double_5 = ((ajBLOlJNissGGLeIVrZx)object_1).Nx * double_1 - ((ajBLOlJNissGGLeIVrZx)object_1).Ny * double_0;
	}

	private static bool gu0e4VidsnA(V3 v3_0, object object_1)
	{
		return Math.Abs(((ajBLOlJNissGGLeIVrZx)object_1).Nx * v3_0.X + ((ajBLOlJNissGGLeIVrZx)object_1).Ny * v3_0.Y + ((ajBLOlJNissGGLeIVrZx)object_1).Nz * v3_0.Z - ((ajBLOlJNissGGLeIVrZx)object_1).D) < 0.5;
	}

	private static double imge4nrx1xZ(List<(double, double)> list_0)
	{
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			(double, double) tuple = list_0[i];
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			(double, double) tuple2 = list_0[(i + 1) % list_0.Count];
			double item3 = tuple2.Item1;
			double item4 = tuple2.Item2;
			num += item * item4 - item3 * item2;
		}
		return num / 2.0;
	}

	private static (double, double) YJHe4s0kDgE(List<(double, double)> list_0)
	{
		return (list_0.Average(((double, double) q) => q.Item1), list_0.Average(((double, double) q) => q.Item2));
	}

	private static bool Auoe4H6PNvn(List<(double, double)> list_0, (double, double) valueTuple_0)
	{
		bool flag = false;
		int num = 0;
		int index = list_0.Count - 1;
		while (num < list_0.Count)
		{
			var (num2, num3) = list_0[num];
			var (num4, num5) = list_0[index];
			if (num3 > valueTuple_0.Item2 != num5 > valueTuple_0.Item2 && valueTuple_0.Item1 < (num4 - num2) * (valueTuple_0.Item2 - num3) / (num5 - num3) + num2)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	internal static bool VGM5DqQPeAZsZpmIthOj()
	{
		return wETgBBQPi0Kfpqn3etXV == null;
	}
}
