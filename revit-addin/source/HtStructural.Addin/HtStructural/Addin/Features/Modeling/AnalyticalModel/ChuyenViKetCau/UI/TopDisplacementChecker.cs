using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class TopDisplacementChecker
{
	private readonly DisplacementCheckConfig Pgijxv7iwnk;

	internal static object CL6ht260PmcHmlZXI21B;

	public TopDisplacementChecker(DisplacementCheckConfig displacementCheckConfig_1)
	{
		Pgijxv7iwnk = displacementCheckConfig_1;
	}

	public List<TopDisplacementResult> Check(List<StoryDisplacementData> disps, List<StoryInfo> geo)
	{
		List<TopDisplacementResult> list = new List<TopDisplacementResult>();
		if (geo == null || !geo.Any() || disps == null || !disps.Any() || !Pgijxv7iwnk.WindCombos.Any())
		{
			return list;
		}
		StoryInfo storyInfo2 = geo.FirstOrDefault((StoryInfo storyInfo4) => storyInfo4.Name.Equals(Pgijxv7iwnk.BaseStory, StringComparison.OrdinalIgnoreCase));
		double num = ((storyInfo2 == null) ? 0.0 : (storyInfo2.Elevation - storyInfo2.Height));
		num += Pgijxv7iwnk.BaseOffset;
		foreach (var g in from d in disps.Where((StoryDisplacementData d) => Pgijxv7iwnk.WindCombos.Contains(d.LoadCase)).ToList()
			group d by new { d.Story, d.LoadCase })
		{
			StoryInfo storyInfo3 = geo.FirstOrDefault((StoryInfo s) => s.Name == g.Key.Story);
			if (storyInfo3 == null)
			{
				continue;
			}
			double num2 = storyInfo3.Elevation - num;
			if (!(num2 <= 0.0))
			{
				double num3 = (from x in g
					where x.Direction == "X"
					select Math.Abs(x.MaxDisp)).DefaultIfEmpty(0.0).Max();
				double num4 = (from y in g
					where y.Direction == "Y"
					select Math.Abs(y.MaxDisp)).DefaultIfEmpty(0.0).Max();
				double num5 = num3 / num2;
				double num6 = num4 / num2;
				bool isOk = !(num5 > Pgijxv7iwnk.TopDispLimitRatio) && num6 <= Pgijxv7iwnk.TopDispLimitRatio;
				list.Add(new TopDisplacementResult
				{
					Story = g.Key.Story,
					LoadCase = g.Key.LoadCase,
					UX = num3 * 1000.0,
					UY = num4 * 1000.0,
					H = num2,
					UxRatio = num5,
					UyRatio = num6,
					IsOk = isOk
				});
			}
		}
		return (from r in list
			orderby geo.FirstOrDefault((StoryInfo x) => x.Name == r.Story)?.Elevation ?? 0.0 descending, r.LoadCase
			select r).ToList();
	}

	internal static bool GB6YdN60Ru6YgiGrZB8X()
	{
		return CL6ht260PmcHmlZXI21B == null;
	}
}
