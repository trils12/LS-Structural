using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemElementFactory
{
	private static object JbNAkv6Fg9YNCwiy2MAb;

	public static HtVec[] hnXNWKj0Y98(HtVec htVec_0, HtVec htVec_1)
	{
		HtVec htVec = htVec_0.Unit();
		HtVec htVec2 = htVec_1 - htVec * htVec_1.Dot(htVec);
		if (htVec2.Length < 1E-08)
		{
			HtVec htVec3 = ((!(Math.Abs(htVec.Z) >= 0.9)) ? new HtVec(0.0, 0.0, 1.0) : new HtVec(1.0, 0.0));
			htVec2 = htVec3 - htVec * htVec3.Dot(htVec);
		}
		htVec2 = htVec2.Unit();
		return new HtVec[3]
		{
			htVec,
			htVec2,
			htVec.Cross(htVec2).Unit()
		};
	}

	public static FemElement Frame(List<FemNode> model, object member, int a, int b, double offset)
	{
		HtVec htVec_ = ((FemSolverModel)(object)model).Nodes[b].P - ((FemSolverModel)(object)model).Nodes[a].P;
		double rSdGNn3A41O = htVec_.Length;
		FemElement Lr9GNVDZIkk;
		if (rSdGNn3A41O >= 0.002)
		{
			((FemMember)member).Section.Validate(((FemMember)member).Name);
			FemSectionProperties section = ((FemMember)member).Section;
			Lr9GNVDZIkk = new FemElement
			{
				Member = (FemMember?)member,
				Nodes = new int[2] { a, b },
				gJ0NWSTWacu = hnXNWKj0Y98(htVec_, ((FemMember)member).By4NS6TFQK1),
				Offset = offset,
				Length = rSdGNn3A41O,
				K = new double[12, 12],
				F = new double[12]
			};
			kBbNWFZjT6T(0, 6, section.E * section.A / rSdGNn3A41O);
			kBbNWFZjT6T(3, 9, section.G * section.w6vNSD2bTo0 / rSdGNn3A41O);
			Lr9GNVDZIkk.CrjNW5DRGde = ((section.g3vNSvF7f4u <= 0.0) ? 0.0 : (12.0 * section.E * section.VAmNSJx4uZF / (section.G * section.g3vNSvF7f4u * rSdGNn3A41O * rSdGNn3A41O)));
			Lr9GNVDZIkk.II1NWurcfvl = ((section.nlHNSBTvD6L <= 0.0) ? 0.0 : (12.0 * section.E * section.wMcNSRbV6Mc / (section.G * section.nlHNSBTvD6L * rSdGNn3A41O * rSdGNn3A41O)));
			z5iNWY44Nwg(new int[4] { 1, 5, 7, 11 }, section.E * section.VAmNSJx4uZF, 1.0, Lr9GNVDZIkk.CrjNW5DRGde);
			z5iNWY44Nwg(new int[4] { 2, 4, 8, 10 }, section.E * section.wMcNSRbV6Mc, -1.0, Lr9GNVDZIkk.II1NWurcfvl);
			double length = (((FemSolverModel)(object)model).Nodes[((FemMember)member).End].P - ((FemSolverModel)(object)model).Nodes[((FemMember)member).p8INSwraEM3].P).Length;
			for (int i = 0; i < 6; i++)
			{
				Lr9GNVDZIkk.BbENW7Ymb8s[i] = !(offset >= 0.002) && ((FemMember)member).cElNSr6x3uh[i];
				Lr9GNVDZIkk.BbENW7Ymb8s[6 + i] = !(Math.Abs(offset + rSdGNn3A41O - length) >= 0.002) && ((FemMember)member).cElNSr6x3uh[6 + i];
			}
			return Lr9GNVDZIkk;
		}
		throw new InvalidOperationException("Thanh có chiều dài bằng 0.");
		void kBbNWFZjT6T(int int_0, int int_1, double double_0)
		{
			Lr9GNVDZIkk.K[int_0, int_0] += double_0;
			Lr9GNVDZIkk.K[int_1, int_1] += double_0;
			Lr9GNVDZIkk.K[int_0, int_1] -= double_0;
			Lr9GNVDZIkk.K[int_1, int_0] -= double_0;
		}
		void z5iNWY44Nwg(object object_1, double double_0, double double_1, double double_2)
		{
			double num = 12.0 * double_0 / ((1.0 + double_2) * rSdGNn3A41O * rSdGNn3A41O * rSdGNn3A41O);
			double num2 = double_1 * 6.0 * double_0 / ((1.0 + double_2) * rSdGNn3A41O * rSdGNn3A41O);
			double num3 = (4.0 + double_2) * double_0 / ((1.0 + double_2) * rSdGNn3A41O);
			double num4 = (2.0 - double_2) * double_0 / ((1.0 + double_2) * rSdGNn3A41O);
			double[,] array = new double[4, 4]
			{
				{
					num,
					num2,
					0.0 - num,
					num2
				},
				{
					num2,
					num3,
					0.0 - num2,
					num4
				},
				{
					0.0 - num,
					0.0 - num2,
					num,
					0.0 - num2
				},
				{
					num2,
					num4,
					0.0 - num2,
					num3
				}
			};
			for (int j = 0; j < 4; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					Lr9GNVDZIkk.K[((int[])object_1)[j], ((int[])object_1)[k]] += array[j, k];
				}
			}
		}
	}

	public static void B2sNWEW0AiV(FemElement femElement_0, HtVec htVec_0, HtVec htVec_1, HtVec htVec_2, HtVec htVec_3)
	{
		HtVec htVec = femElement_0.T1eNWf7k3HS(htVec_0);
		HtVec htVec2 = femElement_0.T1eNWf7k3HS(htVec_1);
		HtVec htVec3 = femElement_0.T1eNWf7k3HS(htVec_2);
		HtVec htVec4 = femElement_0.T1eNWf7k3HS(htVec_3);
		femElement_0.FFcNWqnc9b4.Add((htVec, htVec2, htVec3, htVec4));
		double[] array = new double[3]
		{
			0.0 - Math.Sqrt(0.6),
			0.0,
			Math.Sqrt(0.6)
		};
		double[] array2 = new double[3]
		{
			5.0 / 9.0,
			8.0 / 9.0,
			5.0 / 9.0
		};
		double YYUGNsaZONV = femElement_0.Length;
		for (int i = 0; i < 3; i++)
		{
			double t = (array[i] + 1.0) / 2.0;
			double bLsGNUTNFhW = array2[i] * YYUGNsaZONV / 2.0;
			HtVec htVec5 = htVec * (1.0 - t) + htVec2 * t;
			HtVec htVec6 = htVec3 * (1.0 - t) + htVec4 * t;
			femElement_0.F[0] += bLsGNUTNFhW * (1.0 - t) * htVec5.X;
			femElement_0.F[6] += bLsGNUTNFhW * t * htVec5.X;
			femElement_0.F[3] += bLsGNUTNFhW * (1.0 - t) * htVec6.X;
			femElement_0.F[9] += bLsGNUTNFhW * t * htVec6.X;
			FccNWdjanYG(new int[4] { 1, 5, 7, 11 }, femElement_0.CrjNW5DRGde, htVec5.Y, htVec6.Z, 1.0);
			FccNWdjanYG(new int[4] { 2, 4, 8, 10 }, femElement_0.II1NWurcfvl, htVec5.Z, 0.0 - htVec6.Y, -1.0);
			void FccNWdjanYG(object object_1, double double_0, double double_1, double double_2, double double_3)
			{
				double num = 1.0 + double_0;
				double[] array3 = new double[4]
				{
					(1.0 - 3.0 * t * t + 2.0 * t * t * t + double_0 * (1.0 - t)) / num,
					YYUGNsaZONV * (t - 2.0 * t * t + t * t * t + double_0 * (t - t * t) / 2.0) / num,
					(3.0 * t * t - 2.0 * t * t * t + double_0 * t) / num,
					YYUGNsaZONV * ((0.0 - t) * t + t * t * t - double_0 * (t - t * t) / 2.0) / num
				};
				double[] array4 = new double[4]
				{
					6.0 * (t * t - t) / (YYUGNsaZONV * num),
					(1.0 - 4.0 * t + 3.0 * t * t + double_0 * (1.0 - t)) / num,
					-6.0 * (t * t - t) / (YYUGNsaZONV * num),
					(-2.0 * t + 3.0 * t * t + double_0 * t) / num
				};
				for (int j = 0; j < 4; j++)
				{
					femElement_0.F[((int[])object_1)[j]] += bLsGNUTNFhW * ((j % 2 != 0) ? double_3 : 1.0) * (array3[j] * double_1 + array4[j] * double_2);
				}
			}
		}
	}

	public static void Shape(object p, double r, double s, out double[] n, out double[] dx, out double[] dy, out double det, out double[] jac)
	{
		int[] array = new int[4] { -1, 1, 1, -1 };
		int[] array2 = new int[4] { -1, -1, 1, 1 };
		n = new double[4];
		dx = new double[4];
		dy = new double[4];
		double[] array3 = new double[4];
		double[] array4 = new double[4];
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		for (int i = 0; i < 4; i++)
		{
			n[i] = (1.0 + (double)array[i] * r) * (1.0 + (double)array2[i] * s) / 4.0;
			array3[i] = (double)array[i] * (1.0 + (double)array2[i] * s) / 4.0;
			array4[i] = (double)array2[i] * (1.0 + (double)array[i] * r) / 4.0;
			num += array3[i] * ((HtVec[])p)[i].X;
			num2 += array4[i] * ((HtVec[])p)[i].X;
			num3 += array3[i] * ((HtVec[])p)[i].Y;
			num4 += array4[i] * ((HtVec[])p)[i].Y;
		}
		det = num * num4 - num2 * num3;
		if (det <= 1E-12)
		{
			throw new InvalidOperationException("Lưới sàn có phần tử đảo hoặc suy biến. Kiểm tra biên sàn và kích thước lưới.");
		}
		for (int j = 0; j < 4; j++)
		{
			dx[j] = (num4 * array3[j] - num3 * array4[j]) / det;
			dy[j] = ((0.0 - num2) * array3[j] + num * array4[j]) / det;
		}
		jac = new double[4] { num, num2, num3, num4 };
	}

	public static double[,] DyfNW4VpvYD(HtVec[] htVec_0, double double_0, double double_1)
	{
		Shape(htVec_0, double_0, double_1, out var n, out var dx, out var dy, out var det, out var jac);
		double[,] array = new double[9, 24];
		for (int i = 0; i < 4; i++)
		{
			int num = i * 6;
			array[0, num] = dx[i];
			array[1, num + 1] = dy[i];
			array[2, num] = dy[i];
			array[2, num + 1] = dx[i];
			array[3, num + 4] = dx[i];
			array[4, num + 3] = 0.0 - dy[i];
			array[5, num + 4] = dy[i];
			array[5, num + 3] = 0.0 - dx[i];
			array[8, num] = dy[i] / 2.0;
			array[8, num + 1] = (0.0 - dx[i]) / 2.0;
			array[8, num + 5] = n[i];
		}
		double[] array2 = RiGNWpaxZWo(0.0, -1.0, bool_0: true);
		double[] array3 = RiGNWpaxZWo(0.0, 1.0, bool_0: true);
		double[] array4 = RiGNWpaxZWo(-1.0, 0.0, bool_0: false);
		double[] array5 = RiGNWpaxZWo(1.0, 0.0, bool_0: false);
		for (int j = 0; j < 24; j++)
		{
			double num2 = (1.0 - double_1) * array2[j] / 2.0 + (1.0 + double_1) * array3[j] / 2.0;
			double num3 = (1.0 - double_0) * array4[j] / 2.0 + (1.0 + double_0) * array5[j] / 2.0;
			array[6, j] = (jac[3] * num2 - jac[2] * num3) / det;
			array[7, j] = ((0.0 - jac[1]) * num2 + jac[0] * num3) / det;
		}
		return array;
		double[] RiGNWpaxZWo(double r, double s, bool bool_0)
		{
			Shape(htVec_0, r, s, out var n2, out var dx2, out var dy2, out var _, out var jac2);
			double num4 = ((!bool_0) ? jac2[1] : jac2[0]);
			double num5 = (bool_0 ? jac2[2] : jac2[3]);
			double[] array6 = new double[24];
			for (int k = 0; k < 4; k++)
			{
				array6[6 * k + 2] = num4 * dx2[k] + num5 * dy2[k];
				array6[6 * k + 3] = (0.0 - num5) * n2[k];
				array6[6 * k + 4] = num4 * n2[k];
			}
			return array6;
		}
	}

	public static double[,] hEpNWoy4MKU(string string_0)
	{
		double thickness = ((FemPanel)(object)string_0).Thickness;
		double e = ((FemPanel)(object)string_0).E;
		double nu = ((FemPanel)(object)string_0).Nu;
		if (new double[4]
		{
			thickness,
			e,
			nu,
			((FemPanel)(object)string_0).B0yNSI3XRve
		}.Any((double v) => double.IsNaN(v) || double.IsInfinity(v)) || !(thickness > 0.0) || !(e > 0.0) || !(nu > -1.0) || !(nu < 0.5) || ((FemPanel)(object)string_0).B0yNSI3XRve < 0.0)
		{
			throw new InvalidOperationException("Vật liệu/chiều dày sàn không hợp lệ: " + ((FemPanel)(object)string_0).Name + ".");
		}
		double[,] array = new double[9, 9];
		double num = e * thickness / (1.0 - nu * nu);
		double num2 = num * thickness * thickness / 12.0;
		double num3 = e / (2.0 * (1.0 + nu));
		for (int num4 = 0; num4 < 2; num4++)
		{
			int num5 = num4 * 3;
			double num6 = ((num4 != 0) ? num2 : num);
			array[num5, num5] = (array[num5 + 1, num5 + 1] = num6);
			array[num5, num5 + 1] = (array[num5 + 1, num5] = num6 * nu);
			array[num5 + 2, num5 + 2] = num6 * (1.0 - nu) / 2.0;
		}
		array[6, 6] = (array[7, 7] = 5.0 / 6.0 * num3 * thickness);
		array[8, 8] = 0.0001 * num3 * thickness;
		return array;
	}

	public static FemElement Shell(FemSolverModel model, object panel, Array nodes, HtVec[]? panelAxes = null)
	{
		HtVec MQMGNiylQU2 = model.Nodes[((int[])nodes)[0]].P;
		HtVec htVec;
		HtVec htVec2;
		HtVec htVec3;
		if (panelAxes == null || panelAxes.Length < 3)
		{
			htVec = (model.Nodes[((int[])nodes)[1]].P - MQMGNiylQU2).Unit();
			htVec2 = htVec.Cross(model.Nodes[((int[])nodes)[3]].P - MQMGNiylQU2).Unit();
			htVec3 = htVec2.Cross(htVec);
		}
		else
		{
			htVec = panelAxes[0];
			htVec3 = panelAxes[1];
			htVec2 = panelAxes[2];
		}
		FemElement tKGGNCd3fEi = new FemElement
		{
			Panel = (FemPanel?)panel,
			Nodes = (int[])nodes.Clone(),
			gJ0NWSTWacu = new HtVec[3] { htVec, htVec3, htVec2 },
			K = new double[24, 24],
			F = new double[24]
		};
		tKGGNCd3fEi.Points = tKGGNCd3fEi.Nodes.Select((int i) => tKGGNCd3fEi.T1eNWf7k3HS(model.Nodes[i].P - MQMGNiylQU2)).ToArray();
		double num = 0.0;
		for (int num2 = 0; num2 < 4; num2++)
		{
			int num3 = (num2 + 1) % 4;
			num += tKGGNCd3fEi.Points[num2].X * tKGGNCd3fEi.Points[num3].Y - tKGGNCd3fEi.Points[num3].X * tKGGNCd3fEi.Points[num2].Y;
		}
		if (!(Math.Abs(num) < 1E-10))
		{
			if (!(num >= 0.0))
			{
				int num4 = tKGGNCd3fEi.Nodes[1];
				tKGGNCd3fEi.Nodes[1] = tKGGNCd3fEi.Nodes[3];
				tKGGNCd3fEi.Nodes[3] = num4;
				HtVec htVec4 = tKGGNCd3fEi.Points[1];
				tKGGNCd3fEi.Points[1] = tKGGNCd3fEi.Points[3];
				tKGGNCd3fEi.Points[3] = htVec4;
			}
			double[,] array = hEpNWoy4MKU((string)panel);
			double num5 = 1.0 / Math.Sqrt(3.0);
			double[] array2 = new double[2]
			{
				0.0 - num5,
				num5
			};
			foreach (double num7 in array2)
			{
				double[] array3 = new double[2]
				{
					0.0 - num5,
					num5
				};
				foreach (double num9 in array3)
				{
					Shape(tKGGNCd3fEi.Points, num7, num9, out var _, out var _, out var _, out var det, out var _);
					double[,] array4 = DyfNW4VpvYD(tKGGNCd3fEi.Points, num7, num9);
					double[,] array5 = new double[9, 24];
					for (int num10 = 0; num10 < 9; num10++)
					{
						for (int num11 = 0; num11 < 24; num11++)
						{
							for (int num12 = 0; num12 < 9; num12++)
							{
								array5[num10, num11] += array[num10, num12] * array4[num12, num11];
							}
						}
					}
					for (int num13 = 0; num13 < 24; num13++)
					{
						for (int num14 = 0; num14 < 24; num14++)
						{
							for (int num15 = 0; num15 < 9; num15++)
							{
								tKGGNCd3fEi.K[num13, num14] += array4[num15, num13] * array5[num15, num14] * det;
							}
						}
					}
				}
			}
			return tKGGNCd3fEi;
		}
		throw new InvalidOperationException("Phần tử tấm " + ((FemPanel)panel).Name + " có diện tích cục bộ xấp xỉ 0 (suy biến).");
	}

	public static void BlONWkVxBqR(object object_1, HtVec htVec_0)
	{
		GwiNWAWlhYP(object_1, (HtVec _) => htVec_0);
	}

	public static void GwiNWAWlhYP(object object_1, Func<HtVec, HtVec> func_0)
	{
		double num = 1.0 / Math.Sqrt(3.0);
		double[] array = new double[2]
		{
			0.0 - num,
			num
		};
		foreach (double r in array)
		{
			double[] array2 = new double[2]
			{
				0.0 - num,
				num
			};
			foreach (double s in array2)
			{
				Shape(((FemElement)object_1).Points, r, s, out var n, out var _, out var _, out var det, out var _);
				HtVec arg = default;
				for (int k = 0; k < 4; k++)
				{
					arg += ((FemElement)object_1).Points[k] * n[k];
				}
				HtVec htVec = ((FemElement)object_1).T1eNWf7k3HS(func_0(arg));
				for (int l = 0; l < 4; l++)
				{
					for (int m = 0; m < 3; m++)
					{
						((FemElement)object_1).F[6 * l + m] += n[l] * det * htVec[m];
					}
				}
			}
		}
	}

	internal static bool KPZLHZ6FaVytLNo7pasv()
	{
		return JbNAkv6Fg9YNCwiy2MAb == null;
	}
}
