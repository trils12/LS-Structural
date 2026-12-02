using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamGroupSpatialSorter
{
	public static List<string> pmujwoMY94D(List<BeamBatchItem> list_0, IEnumerable<string> ienumerable_0)
	{
		if (list_0 == null || list_0.Count == 0 || ienumerable_0 == null)
		{
			return new List<string>();
		}
		List<string> list = new List<string>(ienumerable_0);
		if (list.Count > 1)
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			double num3 = double.MaxValue;
			double num4 = double.MinValue;
			foreach (BeamBatchItem item in list_0)
			{
				if (item.X1 != 0.0 || item.Y1 != 0.0 || item.X2 != 0.0 || item.Y2 != 0.0)
				{
					num = Math.Min(num, Math.Min(item.X1, item.X2));
					num2 = Math.Max(num2, Math.Max(item.X1, item.X2));
					num3 = Math.Min(num3, Math.Min(item.Y1, item.Y2));
					num4 = Math.Max(num4, Math.Max(item.Y1, item.Y2));
				}
			}
			if (num != double.MaxValue)
			{
				double num5 = num2 - num;
				double num6 = num4 - num3;
				if (num5 < num6)
				{
					return list.OrderBy((string f) =>
					{
						List<BeamBatchItem> list2 = list_0.Where((BeamBatchItem b) =>
						{
							if (!(b.EtabsName == f))
							{
								return false;
							}
							return b.Y1 != 0.0 || b.Y2 != 0.0;
						}).ToList();
						return (list2.Count == 0) ? 0.0 : list2.Average((BeamBatchItem b) => (b.Y1 + b.Y2) / 2.0);
					}).ToList();
				}
				return list.OrderBy((string f) =>
				{
					List<BeamBatchItem> list2 = list_0.Where((BeamBatchItem b) =>
					{
						if (!(b.EtabsName == f))
						{
							return false;
						}
						return b.X1 != 0.0 || b.X2 != 0.0;
					}).ToList();
					return (list2.Count != 0) ? list2.Average((BeamBatchItem b) => (b.X1 + b.X2) / 2.0) : 0.0;
				}).ToList();
			}
			return list;
		}
		return list;
	}
}
