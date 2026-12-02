using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine;

public static class AutoRebarCandidateGenerator
{
	private static object tVsFiD6gWZ94EUvvb9IM;

	public static List<AutoRebarCandidate> Generate(bool perimeter, AutoRebarCandidate current = null, AutoRebarOptions settings = null)
	{
		settings = settings ?? new AutoRebarOptions();
		double[] array = (from d in settings.Diameters.Where((double d) => d >= settings.DiaMin).Distinct()
			orderby d
			select d).ToArray();
		List<AutoRebarCandidate> list = new List<AutoRebarCandidate>();
		if (!perimeter)
		{
			double[] array2 = array;
			foreach (double boundaryDia in array2)
			{
				foreach (int item in from i in Enumerable.Range(2, settings.MaxBoundaryBars / 2 - 1)
					select i * 2)
				{
					foreach (double item2 in array.Where((double d) => d <= 20.0))
					{
						foreach (int item3 in from i in Enumerable.Range(0, settings.MaxDistributedBars / 2 + 1)
							select i * 2)
						{
							list.Add(new AutoRebarCandidate
							{
								BoundaryDia = boundaryDia,
								BoundaryCount = item,
								DistributedDia = item2,
								DistributedCount = item3
							});
						}
					}
				}
			}
		}
		else
		{
			for (int num2 = 2; num2 <= settings.MaxLongBars; num2 += 2)
			{
				for (int num3 = 2; num3 <= settings.MaxShortBars; num3 += 2)
				{
					double[] array2 = array;
					foreach (double diaPerimeter in array2)
					{
						list.Add(new AutoRebarCandidate
						{
							DiaPerimeter = diaPerimeter,
							CountLong = num2,
							CountShort = num3
						});
					}
				}
			}
		}
		if (current != null)
		{
			list.Add(current);
		}
		List<AutoRebarCandidate> source = (from g in list.GroupBy(r2pNMc7EOcl)
			select g.First()).ToList();
		if (settings.Priority == AutoRebarPriority.MinBarCount)
		{
			return (from c in source
				orderby c.EstimatedBarCount(perimeter), c.TXJNlkDexp0(perimeter)
				select c).ToList();
		}
		if (settings.Priority == AutoRebarPriority.Balanced)
		{
			return (from c in source
				orderby c.TXJNlkDexp0(perimeter), Math.Abs((perimeter ? c.DiaPerimeter : c.BoundaryDia) - 20.0), c.EstimatedBarCount(perimeter)
				select c).ToList();
		}
		return (from c in source
			orderby c.TXJNlkDexp0(perimeter), (!perimeter) ? c.BoundaryDia : c.DiaPerimeter, c.EstimatedBarCount(perimeter)
			select c).ToList();
	}

	private static string r2pNMc7EOcl(AutoRebarCandidate autoRebarCandidate_0)
	{
		return string.Join("|", autoRebarCandidate_0.DiaPerimeter, autoRebarCandidate_0.CountLong, autoRebarCandidate_0.CountShort, autoRebarCandidate_0.BoundaryDia, autoRebarCandidate_0.BoundaryCount, autoRebarCandidate_0.DistributedDia, autoRebarCandidate_0.DistributedCount);
	}

	internal static bool XslR3F6g8tNfFkRfUuIO()
	{
		return tVsFiD6gWZ94EUvvb9IM == null;
	}
}
