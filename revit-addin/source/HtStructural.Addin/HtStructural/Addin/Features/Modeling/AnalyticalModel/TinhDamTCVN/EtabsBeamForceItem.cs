using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class EtabsBeamForceItem
{
	internal static object cwZEko68HjXdVVj34Y1H;

	public string BeamElement { get; set; }

	public string LoadCaseCombo { get; set; }

	public double M3_Start_Top { get; set; }

	public double M3_Start_Bot { get; set; }

	public double M3_Mid_Top { get; set; }

	public double M3_Mid_Bot { get; set; }

	public double M3_End_Top { get; set; }

	public double M3_End_Bot { get; set; }

	public double[] M3_7Points { get; set; }

	public double V2_Start { get; set; }

	public double V2_Mid { get; set; }

	public double V2_End { get; set; }

	public string MomentComponent { get; set; } = "M3";

	public string ShearComponent { get; set; } = "V2";

	public double LocalAxisAngle { get; set; }

	public EtabsBeamForceItem()
	{
	}

	public EtabsBeamForceItem(string beamElement, string loadCaseCombo)
	{
		BeamElement = beamElement;
		LoadCaseCombo = loadCaseCombo;
	}

	public void CalculateEnvelope(List<double> stations, List<double> m3Values, List<double> v2Values)
	{
		int num = Math.Min(stations.Count, Math.Min(m3Values.Count, v2Values.Count));
		if (num == 0)
		{
			return;
		}
		double num2 = stations.Take(num).Min();
		double num3 = stations.Take(num).Max();
		double num4 = num3 - num2;
		double num5 = Math.Max(1E-06, Math.Abs(num4) * 1E-06);
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		double num12 = 0.0;
		double num13 = 0.0;
		double num14 = 0.0;
		for (int i = 0; i < num; i++)
		{
			double num15 = stations[i] - num2;
			double num16 = ((num4 != 0.0) ? (num15 / num4) : 0.0);
			double num17 = m3Values[i];
			double num18 = Math.Abs(v2Values[i]);
			if (!(Math.Abs(stations[i] - num2) > num5))
			{
				if (!(num17 >= num6))
				{
					num6 = num17;
				}
				if (!(num17 <= num7))
				{
					num7 = num17;
				}
				if (num18 > num12)
				{
					num12 = num18;
				}
			}
			if (!(Math.Abs(stations[i] - num3) > num5))
			{
				if (!(num17 >= num10))
				{
					num10 = num17;
				}
				if (!(num17 <= num11))
				{
					num11 = num17;
				}
				if (num18 > num13)
				{
					num13 = num18;
				}
			}
			if (!(num16 <= 0.2) && num16 < 0.8)
			{
				if (!(num17 >= num8))
				{
					num8 = num17;
				}
				if (!(num17 <= num9))
				{
					num9 = num17;
				}
				if (num18 > num14)
				{
					num14 = num18;
				}
			}
		}
		M3_Start_Top = Math.Abs(num6);
		M3_Start_Bot = Math.Abs(num7);
		M3_Mid_Top = Math.Abs(num8);
		M3_Mid_Bot = Math.Abs(num9);
		M3_End_Top = Math.Abs(num10);
		M3_End_Bot = Math.Abs(num11);
		V2_Start = num12;
		V2_Mid = num14;
		V2_End = num13;
		M3_7Points = new double[7];
		for (int j = 0; j < 7; j++)
		{
			double num19 = num2 + (double)j * (num4 / 6.0);
			double num20 = 0.0;
			int num21 = -1;
			for (int k = 0; k < stations.Count; k++)
			{
				if (!(stations[k] < num19 - 1E-05))
				{
					num21 = k;
					break;
				}
			}
			switch (num21)
			{
			default:
			{
				int index = num21 - 1;
				double num22 = stations[index];
				double num23 = stations[num21];
				double num24 = m3Values[index];
				double num25 = m3Values[num21];
				num20 = ((!(Math.Abs(num23 - num22) >= 1E-06)) ? num25 : (num24 + (num25 - num24) * (num19 - num22) / (num23 - num22)));
				break;
			}
			case -1:
				num20 = m3Values[m3Values.Count - 1];
				break;
			case 0:
				num20 = m3Values[0];
				break;
			}
			M3_7Points[j] = num20;
		}
	}

	internal static bool FahWjK68UhbbTO5WKBRa()
	{
		return cwZEko68HjXdVVj34Y1H == null;
	}
}
