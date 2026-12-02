using System;
using System.Collections.Generic;
using System.Diagnostics;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.QuickBeam2D.Core;

public class ContinuousBeamSolver
{
	internal static object Kxqv0e61lT9d5RBB2q3p;

	public ContinuousBeamResult q9VjkPWHyrQ(List<BeamSpan> list_0, List<QuickBeamLoadItem> list_1, bool bool_0, double double_0)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int count = list_0.Count;
		int num = count + 1;
		List<(bool, bool)> list = new List<(bool, bool)>();
		for (int i = 0; i < num; i++)
		{
			BeamSupportType beamSupportType;
			if (i != 0)
			{
				beamSupportType = ((i == num - 1) ? list_0[count - 1].Support : list_0[i].Support);
			}
			else
			{
				beamSupportType = list_0[0].Support;
			}
			if (i == 0 || i == num - 1)
			{
				switch (beamSupportType)
				{
				case BeamSupportType.Fixed:
					list.Add((true, true));
					break;
				case BeamSupportType.Pin:
				case BeamSupportType.Roller:
					list.Add((true, false));
					break;
				default:
					list.Add((false, false));
					break;
				}
			}
			else
			{
				list.Add((true, false));
			}
		}
		int num2 = 0;
		List<int[]> list2 = new List<int[]>();
		for (int j = 0; j < num; j++)
		{
			int num3 = ((!list[j].Item1) ? num2++ : (-1));
			int num4 = ((!list[j].Item2) ? num2++ : (-1));
			list2.Add(new int[2] { num3, num4 });
		}
		List<BeamSpanElement> list3 = new List<BeamSpanElement>();
		double[] array = new double[num2];
		for (int k = 0; k < count; k++)
		{
			BeamSpan beamSpan = list_0[k];
			BeamSpanElement lHTUV8jo33PX481T5nA9 = new BeamSpanElement(k + 1, beamSpan.L, beamSpan.B, beamSpan.H, double_0);
			lHTUV8jo33PX481T5nA9.Dofs = new int[4]
			{
				list2[k][0],
				list2[k][1],
				list2[k + 1][0],
				list2[k + 1][1]
			};
			double num5 = (lHTUV8jo33PX481T5nA9.Q_sw = ((!bool_0) ? 0.0 : (25.0 * beamSpan.B * beamSpan.H * 1.1)));
			if (!(num5 <= 0.0))
			{
				lHTUV8jo33PX481T5nA9.hPJjoJeEmms(num5);
			}
			foreach (QuickBeamLoadItem item in list_1)
			{
				if (item.SpanId != k + 1)
				{
					continue;
				}
				if (!string.Equals(item.Type, "q", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(item.Type, "P", StringComparison.OrdinalIgnoreCase))
					{
						lHTUV8jo33PX481T5nA9.miEjoDieCSL(item.Value, item.Position);
					}
				}
				else
				{
					lHTUV8jo33PX481T5nA9.hPJjoJeEmms(item.Value);
				}
			}
			for (int l = 0; l < 4; l++)
			{
				int num7 = lHTUV8jo33PX481T5nA9.Dofs[l];
				if (num7 >= 0)
				{
					array[num7] += lHTUV8jo33PX481T5nA9.FFix[l];
				}
			}
			list3.Add(lHTUV8jo33PX481T5nA9);
		}
		List<int[]> list4 = new List<int[]>();
		foreach (BeamSpanElement item2 in list3)
		{
			list4.Add(item2.Dofs);
		}
		SkylineMatrix skylineMatrix = new SkylineMatrix(num2);
		skylineMatrix.L5gjoekT9VD(list4, num2);
		foreach (BeamSpanElement item3 in list3)
		{
			skylineMatrix.fEwjolYlPpy(item3.Ke, item3.Dofs);
		}
		SkylineCholeskySolver oPDPDPjojAaLqFtuuTh6 = new SkylineCholeskySolver();
		oPDPDPjojAaLqFtuuTh6.dDcjocTuNCg(skylineMatrix);
		double[] array2 = oPDPDPjojAaLqFtuuTh6.waJjoTIldVs(skylineMatrix, array);
		ContinuousBeamResult continuousBeamResult = new ContinuousBeamResult
		{
			Spans = new List<BeamSpan>(list_0),
			TotalDofs = num2
		};
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		int s;
		for (s = 0; s < count; s++)
		{
			BeamSpanElement lHTUV8jo33PX481T5nA10 = list3[s];
			double length = lHTUV8jo33PX481T5nA10.Length;
			double[] array3 = new double[4]
			{
				(lHTUV8jo33PX481T5nA10.Dofs[0] < 0) ? 0.0 : array2[lHTUV8jo33PX481T5nA10.Dofs[0]],
				(lHTUV8jo33PX481T5nA10.Dofs[1] < 0) ? 0.0 : array2[lHTUV8jo33PX481T5nA10.Dofs[1]],
				(lHTUV8jo33PX481T5nA10.Dofs[2] < 0) ? 0.0 : array2[lHTUV8jo33PX481T5nA10.Dofs[2]],
				(lHTUV8jo33PX481T5nA10.Dofs[3] < 0) ? 0.0 : array2[lHTUV8jo33PX481T5nA10.Dofs[3]]
			};
			double[] array4 = new double[4];
			for (int m = 0; m < 4; m++)
			{
				for (int n = 0; n < 4; n++)
				{
					array4[m] += lHTUV8jo33PX481T5nA10.Ke[m, n] * array3[n];
				}
				array4[m] -= lHTUV8jo33PX481T5nA10.FFix[m];
			}
			double num12 = array4[0];
			double num13 = 0.0 - array4[1];
			int num14 = 60;
			List<double> list5 = new List<double>();
			List<double> list6 = new List<double>();
			List<double> list7 = new List<double>();
			List<double> list8 = new List<double>();
			List<QuickBeamLoadItem> list9 = list_1.FindAll((QuickBeamLoadItem ld) => ld.SpanId == s + 1);
			QuickBeamLoadItem quickBeamLoadItem = list9.Find((QuickBeamLoadItem ld) => string.Equals(ld.Type, "P", StringComparison.OrdinalIgnoreCase));
			double num15 = -1000000000.0;
			double m_MidX = 0.0;
			double num16 = 0.0;
			double u_MaxX = 0.0;
			double num17 = lHTUV8jo33PX481T5nA10.Q_sw;
			foreach (QuickBeamLoadItem item4 in list9)
			{
				if (string.Equals(item4.Type, "q", StringComparison.OrdinalIgnoreCase))
				{
					num17 += item4.Value;
				}
			}
			for (int num18 = 0; num18 <= num14; num18++)
			{
				double num19 = (double)num18 / (double)num14 * length;
				double num20 = num12;
				double num21 = num13 + num12 * num19;
				if (!(lHTUV8jo33PX481T5nA10.Q_sw <= 0.0))
				{
					num20 -= lHTUV8jo33PX481T5nA10.Q_sw * num19;
					num21 -= 0.5 * lHTUV8jo33PX481T5nA10.Q_sw * num19 * num19;
				}
				foreach (QuickBeamLoadItem item5 in list9)
				{
					if (!string.Equals(item5.Type, "q", StringComparison.OrdinalIgnoreCase))
					{
						if (string.Equals(item5.Type, "P", StringComparison.OrdinalIgnoreCase) && num19 >= item5.Position)
						{
							num20 -= item5.Value;
							num21 -= item5.Value * (num19 - item5.Position);
						}
					}
					else
					{
						num20 -= item5.Value * num19;
						num21 -= 0.5 * item5.Value * num19 * num19;
					}
				}
				double num22 = lHTUV8jo33PX481T5nA10.sYejob8auNt(num19, array3, num17, quickBeamLoadItem?.Value, quickBeamLoadItem?.Position) * 1000.0;
				list5.Add(num19);
				list6.Add(num21);
				list7.Add(num20);
				list8.Add(num22);
				if (!(num21 <= num15))
				{
					num15 = num21;
					m_MidX = num19;
				}
				if (!(Math.Abs(num22) <= Math.Abs(num16)))
				{
					num16 = num22;
					u_MaxX = num19;
				}
				if (!(num21 <= num8))
				{
					num8 = num21;
				}
				if (!(num21 >= num9))
				{
					num9 = num21;
				}
				if (!(Math.Abs(num20) <= num10))
				{
					num10 = Math.Abs(num20);
				}
				if (!(Math.Abs(num22) <= num11))
				{
					num11 = Math.Abs(num22);
				}
			}
			BeamSpanDiagram beamSpanDiagram = new BeamSpanDiagram
			{
				SpanIndex = s,
				L = length,
				B = lHTUV8jo33PX481T5nA10.Width,
				H = lHTUV8jo33PX481T5nA10.Height,
				Xs = list5,
				Ms = list6,
				Vs = list7,
				Us = list8,
				M_Left = list6[0],
				M_Right = list6[list6.Count - 1],
				M_MidMax = num15,
				M_MidX = m_MidX,
				V_Left = list7[0],
				V_Right = list7[list7.Count - 1],
				V_MaxSpan = 0.0,
				U_MaxSpan = num16,
				U_MaxX = u_MaxX,
				U_Longterm = num16 * 2.5,
				U_Limit = length * 1000.0 / 400.0,
				PointLoadVal = quickBeamLoadItem?.Value,
				PointLoadPos = quickBeamLoadItem?.Position
			};
			double num23 = 0.0;
			foreach (double item6 in list7)
			{
				if (Math.Abs(item6) > num23)
				{
					num23 = Math.Abs(item6);
				}
			}
			beamSpanDiagram.V_MaxSpan = num23;
			continuousBeamResult.SpanDiagrams.Add(beamSpanDiagram);
		}
		stopwatch.Stop();
		continuousBeamResult.M_Max = num8;
		continuousBeamResult.M_Min = num9;
		continuousBeamResult.V_Max = num10;
		continuousBeamResult.U_Max = num11;
		continuousBeamResult.SolveTimeMs = stopwatch.Elapsed.TotalMilliseconds;
		return continuousBeamResult;
	}

	internal static bool YAtHTy61MH6kMBPrcSm7()
	{
		return Kxqv0e61lT9d5RBB2q3p == null;
	}
}
