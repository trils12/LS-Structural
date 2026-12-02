using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemPanelLoad
{
	public string Case = "";

	public int PanelId;

	public List<HtVec> DvKNSk3UHtR = new List<HtVec>();

	public HtVec Force;

	public List<List<HtVec>> jqrNSAuhW2D = new List<List<HtVec>>();

	public List<HtVec> qQ6NSFoYV1k = new List<HtVec>();

	public List<HtVec> p6eNSYPPZgd = new List<HtVec>();

	internal static object tbJy3Y6FXRVYU31jmYGg;

	public HtVec sZ5NSo67Tbj(HtVec htVec_0)
	{
		if (qQ6NSFoYV1k.Count >= 2)
		{
			HtVec b = qQ6NSFoYV1k[1] - qQ6NSFoYV1k[0];
			HtVec htVec = htVec_0 - qQ6NSFoYV1k[0];
			if (b.Length >= 0.002)
			{
				if (qQ6NSFoYV1k.Count != 2)
				{
					HtVec b2 = qQ6NSFoYV1k[2] - qQ6NSFoYV1k[0];
					double num = b.Dot(b);
					double num2 = b.Dot(b2);
					double num3 = b2.Dot(b2);
					double num4 = num * num3 - num2 * num2;
					if (num4 >= 1E-14)
					{
						double num5 = (num3 * htVec.Dot(b) - num2 * htVec.Dot(b2)) / num4;
						double num6 = (num * htVec.Dot(b2) - num2 * htVec.Dot(b)) / num4;
						return p6eNSYPPZgd[0] + (p6eNSYPPZgd[1] - p6eNSYPPZgd[0]) * num5 + (p6eNSYPPZgd[2] - p6eNSYPPZgd[0]) * num6;
					}
					throw new InvalidOperationException("Ba điểm tham chiếu tải sàn thẳng hàng.");
				}
				return p6eNSYPPZgd[0] + (p6eNSYPPZgd[1] - p6eNSYPPZgd[0]) * (htVec.Dot(b) / b.Dot(b));
			}
			throw new InvalidOperationException("Hai điểm tham chiếu tải sàn trùng nhau.");
		}
		return Force;
	}

	internal static bool ntCTrG6F0LIZS88gHJGk()
	{
		return tbJy3Y6FXRVYU31jmYGg == null;
	}
}
