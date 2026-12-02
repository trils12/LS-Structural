using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

internal class SlabRebarOptimizer
{
	private class dyT5dUDByerWVRJ3Ecis
	{
		[CompilerGenerated]
		private string X9JDBSa6PVe;

		[CompilerGenerated]
		private double tpNDBWwpwLn;

		[CompilerGenerated]
		private int S17DB8gRMdx;

		private static object nmZZhbfW7y0ovdTev5lJ;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return X9JDBSa6PVe;
			}
			[CompilerGenerated]
			set
			{
				X9JDBSa6PVe = value;
			}
		}

		public double As
		{
			[CompilerGenerated]
			get
			{
				return tpNDBWwpwLn;
			}
			[CompilerGenerated]
			set
			{
				tpNDBWwpwLn = value;
			}
		}

		public int Spacing
		{
			[CompilerGenerated]
			get
			{
				return S17DB8gRMdx;
			}
			[CompilerGenerated]
			set
			{
				S17DB8gRMdx = value;
			}
		}

		internal static bool vpdtDHfWOJJiOT1fMHKW()
		{
			return nmZZhbfW7y0ovdTev5lJ == null;
		}
	}

	internal static object J4Ws4BQpzZnqTSTug6VO;

	public SlabOptimizationResult uPw9hk5f84u(SlabDesignResult slabDesignResult_0, SlabRebarLayer slabRebarLayer_0)
	{
		SlabOptimizationResult slabOptimizationResult = new SlabOptimizationResult
		{
			Design = slabDesignResult_0
		};
		double as_req = slabDesignResult_0.As_req;
		if (as_req > 0.0)
		{
			double num = 0.0;
			string text = "";
			double xRnDBuvfg5i = as_req;
			if (slabRebarLayer_0.UseContinuousRebar)
			{
				num = MG59hFKGxXf(slabRebarLayer_0.ContinuousDiameter, slabRebarLayer_0.ContinuousSpacing);
				text = $"{slabRebarLayer_0.ContinuousDiameter}a{slabRebarLayer_0.ContinuousSpacing}";
				if (!(num < as_req))
				{
					slabOptimizationResult.As_prov = num;
					slabOptimizationResult.LayoutName = text;
					return slabOptimizationResult;
				}
				xRnDBuvfg5i = as_req - num;
			}
			List<int> list = (from x in slabRebarLayer_0.Diamonds
				where x.IsSelected
				select x.Diameter).ToList();
			List<int> list2 = (from x in slabRebarLayer_0.Diamonds
				where x.Spacing.HasValue && x.Spacing.Value > 0
				select x.Spacing.Value).Distinct().ToList();
			if (list.Count == 0)
			{
				list.Add(10);
			}
			if (list2.Count == 0)
			{
				list2.AddRange(new int[3] { 200, 150, 100 });
			}
			bool bool_ = !slabRebarLayer_0.UseContinuousRebar;
			List<dyT5dUDByerWVRJ3Ecis> source = aaS9hAg5oH1(list, list2, bool_);
			dyT5dUDByerWVRJ3Ecis dyT5dUDByerWVRJ3Ecis2 = source.FirstOrDefault((dyT5dUDByerWVRJ3Ecis c) => c.As >= xRnDBuvfg5i);
			if (dyT5dUDByerWVRJ3Ecis2 != null)
			{
				slabOptimizationResult.As_prov = num + dyT5dUDByerWVRJ3Ecis2.As;
				slabOptimizationResult.LayoutName = ((!string.IsNullOrEmpty(text)) ? (text + "+" + dyT5dUDByerWVRJ3Ecis2.Name) : dyT5dUDByerWVRJ3Ecis2.Name);
			}
			else
			{
				dyT5dUDByerWVRJ3Ecis dyT5dUDByerWVRJ3Ecis3 = source.Last();
				slabOptimizationResult.As_prov = num + dyT5dUDByerWVRJ3Ecis3.As;
				slabOptimizationResult.LayoutName = ((!string.IsNullOrEmpty(text)) ? (text + "+" + dyT5dUDByerWVRJ3Ecis3.Name) : dyT5dUDByerWVRJ3Ecis3.Name);
			}
			return slabOptimizationResult;
		}
		if (slabRebarLayer_0.UseContinuousRebar)
		{
			slabOptimizationResult.As_prov = MG59hFKGxXf(slabRebarLayer_0.ContinuousDiameter, slabRebarLayer_0.ContinuousSpacing);
		}
		else
		{
			slabOptimizationResult.As_prov = 0.0;
		}
		slabOptimizationResult.LayoutName = "-";
		return slabOptimizationResult;
	}

	private List<dyT5dUDByerWVRJ3Ecis> aaS9hAg5oH1(List<int> list_0, List<int> list_1, bool bool_0)
	{
		List<dyT5dUDByerWVRJ3Ecis> list = new List<dyT5dUDByerWVRJ3Ecis>();
		foreach (int item in list_0)
		{
			foreach (int item2 in list_1)
			{
				list.Add(new dyT5dUDByerWVRJ3Ecis
				{
					Name = $"{item}a{item2}",
					As = MG59hFKGxXf(item, item2),
					Spacing = item2
				});
			}
		}
		if (bool_0 && list_0.Count > 0 && list_1.Count > 0)
		{
			List<dyT5dUDByerWVRJ3Ecis> list2 = list.ToList();
			for (int i = 0; i < list2.Count; i++)
			{
				for (int j = i; j < list2.Count; j++)
				{
					dyT5dUDByerWVRJ3Ecis dyT5dUDByerWVRJ3Ecis2 = list2[i];
					dyT5dUDByerWVRJ3Ecis dyT5dUDByerWVRJ3Ecis3 = list2[j];
					if (dyT5dUDByerWVRJ3Ecis2.Spacing == dyT5dUDByerWVRJ3Ecis3.Spacing)
					{
						list.Add(new dyT5dUDByerWVRJ3Ecis
						{
							Name = dyT5dUDByerWVRJ3Ecis2.Name + "+" + dyT5dUDByerWVRJ3Ecis3.Name,
							As = dyT5dUDByerWVRJ3Ecis2.As + dyT5dUDByerWVRJ3Ecis3.As,
							Spacing = dyT5dUDByerWVRJ3Ecis2.Spacing
						});
					}
				}
			}
		}
		return (from c in list
			group c by Math.Round(c.As, 1) into g
			select g.First() into c
			orderby c.As
			select c).ToList();
	}

	private double MG59hFKGxXf(int int_0, int int_1)
	{
		if (int_1 > 0)
		{
			return 1000.0 / (double)int_1 * (Math.PI * (double)int_0 * (double)int_0 / 4.0);
		}
		return 0.0;
	}

	internal static bool GkBOsCQtVmqv5dRQvrZe()
	{
		return J4Ws4BQpzZnqTSTug6VO == null;
	}
}
