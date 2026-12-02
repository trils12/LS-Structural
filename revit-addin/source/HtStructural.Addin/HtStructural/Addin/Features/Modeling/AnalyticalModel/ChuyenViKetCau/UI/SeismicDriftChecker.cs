using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.Checks;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ChuyenViKetCau.UI;

public class SeismicDriftChecker
{
	private readonly DisplacementCheckConfig NAojxJoiV9m;

	internal static object eFDMRR60TX6igjW1n6iN;

	public SeismicDriftChecker(DisplacementCheckConfig displacementCheckConfig_1)
	{
		NAojxJoiV9m = displacementCheckConfig_1;
	}

	public List<DriftCheckResult> Check(List<StoryDriftData> drifts, List<StoryInfo> geo)
	{
		List<DriftCheckResult> list = new List<DriftCheckResult>();
		if (geo == null || !geo.Any() || drifts == null || !drifts.Any() || !NAojxJoiV9m.WindCombos.Any())
		{
			return list;
		}
		Dictionary<string, StoryInfo> dictionary = geo.ToDictionary((StoryInfo g) => g.Name);
		foreach (StoryDriftData item in drifts.Where((StoryDriftData storyDriftData_0) => NAojxJoiV9m.WindCombos.Contains(storyDriftData_0.LoadCase)))
		{
			dictionary.TryGetValue(item.Story, out var value);
			double num = Math.Abs(item.Drift);
			list.Add(new DriftCheckResult
			{
				Story = item.Story,
				LoadCase = item.LoadCase,
				Direction = item.Direction,
				StoryHeight_m = (value?.Height ?? 0.0),
				Elevation_m = (value?.Elevation ?? 0.0),
				Actual = num,
				Limit = NAojxJoiV9m.DriftWindLimitRatio,
				Ratio = ((NAojxJoiV9m.DriftWindLimitRatio <= 0.0) ? 0.0 : (num / NAojxJoiV9m.DriftWindLimitRatio)),
				IsOk = (num <= NAojxJoiV9m.DriftWindLimitRatio),
				Type = CheckType.StoryDriftWind,
				Formula = ((num <= 0.0) ? "Δu/h=0" : $"Δu/h=1/{(int)(1.0 / num):N0} ≤ 1/{(int)(1.0 / NAojxJoiV9m.DriftWindLimitRatio):N0}")
			});
		}
		return list;
	}

	[CompilerGenerated]
	private bool JNnjxRmQy3r(StoryDriftData storyDriftData_0)
	{
		return NAojxJoiV9m.WindCombos.Contains(storyDriftData_0.LoadCase);
	}

	internal static bool TsUFbr603qE4WnyBQN1f()
	{
		return eFDMRR60TX6igjW1n6iN == null;
	}
}
