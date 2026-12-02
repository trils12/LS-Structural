using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.Checks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class WindDriftChecker
{
	private readonly DisplacementCheckConfig pydjx38Gfp4;

	private static object iSpXFI60j6RUmR8w7Egt;

	public WindDriftChecker(DisplacementCheckConfig displacementCheckConfig_1)
	{
		pydjx38Gfp4 = displacementCheckConfig_1;
	}

	public List<DriftCheckResult> Check(List<StoryDriftData> drifts, List<StoryInfo> geo)
	{
		List<DriftCheckResult> list = new List<DriftCheckResult>();
		if (geo == null || !geo.Any() || drifts == null || !drifts.Any() || !pydjx38Gfp4.SeismicCombos.Any())
		{
			return list;
		}
		Dictionary<string, StoryInfo> dictionary = geo.ToDictionary((StoryInfo g) => g.Name);
		foreach (StoryDriftData item in drifts.Where((StoryDriftData storyDriftData_0) => pydjx38Gfp4.SeismicCombos.Contains(storyDriftData_0.LoadCase)))
		{
			dictionary.TryGetValue(item.Story, out var value);
			double num = Math.Abs(item.Drift);
			double num2 = num * pydjx38Gfp4.SeismicNu;
			list.Add(new DriftCheckResult
			{
				Story = item.Story,
				LoadCase = item.LoadCase,
				Direction = item.Direction,
				StoryHeight_m = (value?.Height ?? 0.0),
				Elevation_m = (value?.Elevation ?? 0.0),
				Actual = num2,
				Limit = pydjx38Gfp4.SeismicDriftLimit,
				Ratio = ((pydjx38Gfp4.SeismicDriftLimit <= 0.0) ? 0.0 : (num2 / pydjx38Gfp4.SeismicDriftLimit)),
				IsOk = (num2 <= pydjx38Gfp4.SeismicDriftLimit),
				Type = CheckType.StoryDriftSeismic,
				Formula = $"dr·ν = {num:F5} × {pydjx38Gfp4.SeismicNu} = {num2:F5} ≤ {pydjx38Gfp4.SeismicDriftLimit}"
			});
		}
		return list;
	}

	[CompilerGenerated]
	private bool a3ZjxTpkCmh(StoryDriftData storyDriftData_0)
	{
		return pydjx38Gfp4.SeismicCombos.Contains(storyDriftData_0.LoadCase);
	}

	internal static bool BXKSa360NB0JIYTpkcOH()
	{
		return iSpXFI60j6RUmR8w7Egt == null;
	}
}
