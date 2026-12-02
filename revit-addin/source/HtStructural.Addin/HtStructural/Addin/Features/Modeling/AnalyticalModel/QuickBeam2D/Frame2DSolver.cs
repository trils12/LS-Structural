using System;
using System.Collections.Generic;
using System.Diagnostics;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D;

public class Frame2DSolver
{
	internal static object N4VoM561GW9PK2m7KWHW;

	public FrameAnalysisResult ftxjAgbLp5X(List<FrameNode> list_0, List<FrameElement2D> list_1, bool bool_0, double double_0)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		FrameAnalysisResult frameAnalysisResult = new FrameAnalysisResult
		{
			Nodes = list_0,
			Elements = list_1
		};
		if (list_0 == null || list_0.Count < 2 || list_1 == null || list_1.Count == 0)
		{
			stopwatch.Stop();
			frameAnalysisResult.SolveTimeMs = stopwatch.Elapsed.TotalMilliseconds;
			return frameAnalysisResult;
		}
		Dictionary<int, FrameNode> dictionary = new Dictionary<int, FrameNode>();
		foreach (FrameNode item4 in list_0)
		{
			dictionary[item4.Id] = item4;
		}
		foreach (FrameElement2D item5 in list_1)
		{
			if (dictionary.ContainsKey(item5.NodeIId) && dictionary.ContainsKey(item5.NodeJId))
			{
				FrameNode xgv5JKjkRWW37IT2r6fZ_ = dictionary[item5.NodeIId];
				FrameNode frameNode_2 = dictionary[item5.NodeJId];
				item5.E = double_0;
				item5.nftjkXcRyof(xgv5JKjkRWW37IT2r6fZ_, frameNode_2);
			}
		}
		int num = 0;
		foreach (FrameNode item6 in list_0)
		{
			item6.DofUx = ((!item6.FixUx) ? num++ : (-1));
			item6.DofUy = ((!item6.FixUy) ? num++ : (-1));
			item6.DofRz = ((!item6.FixRz) ? num++ : (-1));
		}
		frameAnalysisResult.TotalDofs = num;
		if (num != 0)
		{
			foreach (FrameElement2D item7 in list_1)
			{
				FrameNode frameNode = dictionary[item7.NodeIId];
				FrameNode frameNode2 = dictionary[item7.NodeJId];
				item7.GlobalDofs = new int[6] { frameNode.DofUx, frameNode.DofUy, frameNode.DofRz, frameNode2.DofUx, frameNode2.DofUy, frameNode2.DofRz };
			}
			double[] array = new double[num];
			foreach (FrameElement2D item8 in list_1)
			{
				item8.r99jkIf869U();
				double num2 = (item8.Q_sw = ((!bool_0) ? 0.0 : (25.0 * item8.Width * item8.Height * 1.1)));
				if (!(num2 <= 0.0))
				{
					item8.cbPjkyaUqVV(num2);
				}
				if (!(item8.Q <= 0.0))
				{
					item8.cbPjkyaUqVV(item8.Q);
				}
				if (item8.PointLoadP.HasValue && item8.PointLoadPos.HasValue && item8.PointLoadP.Value > 0.0)
				{
					item8.phDjkS7QJtG(item8.PointLoadP.Value, item8.PointLoadPos.Value);
				}
				for (int i = 0; i < 6; i++)
				{
					int num4 = item8.GlobalDofs[i];
					if (num4 >= 0)
					{
						array[num4] += item8.FFixGlobal[i];
					}
				}
			}
			List<int[]> list = new List<int[]>();
			foreach (FrameElement2D item9 in list_1)
			{
				list.Add(item9.GlobalDofs);
			}
			SkylineMatrix skylineMatrix = new SkylineMatrix(num);
			skylineMatrix.L5gjoekT9VD(list, num);
			foreach (FrameElement2D item10 in list_1)
			{
				skylineMatrix.fEwjolYlPpy(item10.KeGlobal, item10.GlobalDofs);
			}
			SkylineCholeskySolver oPDPDPjojAaLqFtuuTh6 = new SkylineCholeskySolver();
			oPDPDPjojAaLqFtuuTh6.dDcjocTuNCg(skylineMatrix);
			double[] array2 = oPDPDPjojAaLqFtuuTh6.waJjoTIldVs(skylineMatrix, array);
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			double num10 = 0.0;
			foreach (FrameElement2D item11 in list_1)
			{
				FrameNode frameNode3 = dictionary[item11.NodeIId];
				FrameNode frameNode4 = dictionary[item11.NodeJId];
				double length = item11.Length;
				double[] array3 = new double[6];
				for (int j = 0; j < 6; j++)
				{
					int num11 = item11.GlobalDofs[j];
					array3[j] = ((num11 >= 0 && num11 < num) ? array2[num11] : 0.0);
				}
				double[] array4 = new double[6];
				for (int k = 0; k < 6; k++)
				{
					double num12 = 0.0;
					for (int l = 0; l < 6; l++)
					{
						num12 += item11.TMatrix[k, l] * array3[l];
					}
					array4[k] = num12;
				}
				double[] array5 = new double[6];
				for (int m = 0; m < 6; m++)
				{
					double num13 = 0.0;
					for (int n = 0; n < 6; n++)
					{
						num13 += item11.KeLocal[m, n] * array4[n];
					}
					array5[m] = num13 - item11.FFixLocal[m];
				}
				double num14 = array5[0];
				double num15 = array5[1];
				double num16 = 0.0 - array5[2];
				int num17 = 0;
				int num18 = 0;
				foreach (FrameElement2D item12 in list_1)
				{
					if (item12.NodeIId == frameNode3.Id || item12.NodeJId == frameNode3.Id)
					{
						num17++;
					}
					if (item12.NodeIId == frameNode4.Id || item12.NodeJId == frameNode4.Id)
					{
						num18++;
					}
				}
				if (!frameNode3.FixRz && num17 <= 1)
				{
					num16 = 0.0;
				}
				double num19 = item11.Q_sw + item11.Q;
				double num20 = (0.0 - num19) * item11.SinA;
				double num21 = (0.0 - num19) * item11.CosA;
				double num22 = 0.0;
				double num23 = 0.0;
				double num24 = 0.0;
				if (item11.PointLoadP.HasValue && item11.PointLoadPos.HasValue)
				{
					num22 = (0.0 - item11.PointLoadP.Value) * item11.SinA;
					num23 = (0.0 - item11.PointLoadP.Value) * item11.CosA;
					num24 = item11.PointLoadPos.Value;
				}
				int num25 = 60;
				List<double> list2 = new List<double>();
				List<double> list3 = new List<double>();
				List<double> list4 = new List<double>();
				List<double> list5 = new List<double>();
				List<double> list6 = new List<double>();
				List<double> list7 = new List<double>();
				List<double> list8 = new List<double>();
				double num26 = -1000000000.0;
				double m_MidX = 0.0;
				double num27 = 0.0;
				double u_MaxX = 0.0;
				for (int num28 = 0; num28 <= num25; num28++)
				{
					double num29 = (double)num28 / (double)num25 * length;
					double num30 = 0.0 - num14 - num20 * num29;
					if (item11.PointLoadP.HasValue && num29 >= num24)
					{
						num30 -= num22;
					}
					double num31 = num15 + num21 * num29;
					if (item11.PointLoadP.HasValue && num29 >= num24)
					{
						num31 += num23;
					}
					double num32 = num16 + num15 * num29 + 0.5 * num21 * num29 * num29;
					if (item11.PointLoadP.HasValue && num29 >= num24)
					{
						num32 += num23 * (num29 - num24);
					}
					if (num28 == num25 && !frameNode4.FixRz && num18 <= 1)
					{
						num32 = 0.0;
					}
					double num33 = num29 / length;
					double num34 = num33 * num33;
					double num35 = num34 * num33;
					double num36 = 1.0 - 3.0 * num34 + 2.0 * num35;
					double num37 = length * (num33 - 2.0 * num34 + num35);
					double num38 = 3.0 * num34 - 2.0 * num35;
					double num39 = length * (0.0 - num34 + num35);
					double num40 = num36 * array4[1] + num37 * array4[2] + num38 * array4[4] + num39 * array4[5];
					if (!(Math.Abs(num21) <= 1E-06) && item11.EI > 0.0)
					{
						num40 += num21 * (num29 * num29) * Math.Pow(length - num29, 2.0) / (24.0 * item11.EI);
					}
					if (Math.Abs(num23) > 1E-06 && item11.EI > 0.0 && item11.PointLoadPos.HasValue)
					{
						double num41 = Math.Min(Math.Max(0.01, item11.PointLoadPos.Value), length - 0.01);
						double num42 = length - num41;
						if (num29 > num41)
						{
							double num43 = length - num29;
							num40 += num23 * (num41 * num41) * (num43 * num43) * (3.0 * num42 * length - 3.0 * num42 * num43 - num41 * num43) / (6.0 * item11.EI * length * length * length);
						}
						else
						{
							num40 += num23 * (num42 * num42) * (num29 * num29) * (3.0 * num41 * length - 3.0 * num41 * num29 - num42 * num29) / (6.0 * item11.EI * length * length * length);
						}
					}
					double num44 = (1.0 - num33) * array4[0] + num33 * array4[3];
					double item = (num44 * item11.CosA - num40 * item11.SinA) * 1000.0;
					double item2 = (num44 * item11.SinA + num40 * item11.CosA) * 1000.0;
					double num45 = num40 * 1000.0;
					list2.Add(num29);
					list3.Add(num32);
					list4.Add(num31);
					list5.Add(num30);
					list6.Add(num45);
					list7.Add(item);
					list8.Add(item2);
					if (num32 > num26)
					{
						num26 = num32;
						m_MidX = num29;
					}
					if (!(Math.Abs(num45) <= Math.Abs(num27)))
					{
						num27 = num45;
						u_MaxX = num29;
					}
					if (!(num32 <= num5))
					{
						num5 = num32;
					}
					if (!(num32 >= num6))
					{
						num6 = num32;
					}
					if (!(Math.Abs(num31) <= num7))
					{
						num7 = Math.Abs(num31);
					}
					if (!(num30 <= num8))
					{
						num8 = num30;
					}
					if (!(num30 >= num9))
					{
						num9 = num30;
					}
					if (!(Math.Abs(num45) <= num10))
					{
						num10 = Math.Abs(num45);
					}
				}
				double num46 = 0.0;
				foreach (double item13 in list4)
				{
					if (Math.Abs(item13) > num46)
					{
						num46 = Math.Abs(item13);
					}
				}
				double num47 = 0.0;
				foreach (double item14 in list5)
				{
					if (Math.Abs(item14) > num47)
					{
						num47 = Math.Abs(item14);
					}
				}
				FrameMemberDiagram item3 = new FrameMemberDiagram
				{
					ElementId = item11.Id,
					L = length,
					B = item11.Width,
					H = item11.Height,
					AlphaRad = item11.AlphaRad,
					Xi = frameNode3.X,
					Yi = frameNode3.Y,
					Xj = frameNode4.X,
					Yj = frameNode4.Y,
					Xs = list2,
					Ms = list3,
					Vs = list4,
					Ns = list5,
					Us_defl = list6,
					DeflX_global = list7,
					DeflY_global = list8,
					M_Left = list3[0],
					M_Right = list3[list3.Count - 1],
					M_MidMax = num26,
					M_MidX = m_MidX,
					V_Left = list4[0],
					V_Right = list4[list4.Count - 1],
					V_MaxSpan = num46,
					N_Left = list5[0],
					N_Right = list5[list5.Count - 1],
					N_MaxSpan = num47,
					U_MaxSpan = num27,
					U_MaxX = u_MaxX,
					U_Longterm = num27 * 2.5,
					U_Limit = length * 1000.0 / 400.0,
					PointLoadVal = item11.PointLoadP,
					PointLoadPos = item11.PointLoadPos
				};
				frameAnalysisResult.MemberDiagrams.Add(item3);
			}
			stopwatch.Stop();
			frameAnalysisResult.M_Max = num5;
			frameAnalysisResult.M_Min = num6;
			frameAnalysisResult.V_Max = num7;
			frameAnalysisResult.N_Max = num8;
			frameAnalysisResult.N_Min = num9;
			frameAnalysisResult.U_Max = num10;
			frameAnalysisResult.SolveTimeMs = stopwatch.Elapsed.TotalMilliseconds;
			return frameAnalysisResult;
		}
		stopwatch.Stop();
		frameAnalysisResult.SolveTimeMs = stopwatch.Elapsed.TotalMilliseconds;
		return frameAnalysisResult;
	}

	internal static bool wT2kQC61hIFCJhBaLAZG()
	{
		return N4VoM561GW9PK2m7KWHW == null;
	}
}
