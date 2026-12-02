using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.StairFamily.Models;

public sealed class Stair2DRebarConfig
{
	internal static object GXQIX6rLwJY7CTTQmVDo;

	[JsonProperty("StairName")]
	public string StairName { get; set; } = "CT1";

	[JsonProperty("BottomFloorName")]
	public string BottomFloorName { get; set; } = "TẦNG 1";

	[JsonProperty("TopFloorName")]
	public string TopFloorName { get; set; } = "TẦNG 2";

	[JsonProperty("BottomElevM")]
	public double BottomElevM { get; set; }

	[JsonProperty("SectionScale")]
	public int SectionScale { get; set; } = 25;

	[JsonProperty("PlanScale")]
	public int PlanScale { get; set; } = 50;

	[JsonProperty("CoverMm")]
	public double CoverMm { get; set; } = 20.0;

	[JsonProperty("MainBotSpec")]
	public string MainBotSpec { get; set; } = "d10a150";

	[JsonProperty("MainTopSpec")]
	public string MainTopSpec { get; set; } = "d10a150";

	[JsonProperty("DistFlightSpec")]
	public string DistFlightSpec { get; set; } = "d8a200";

	[JsonProperty("DistLandingSpec")]
	public string DistLandingSpec { get; set; } = "d10a150";

	[JsonProperty("ContinuousTwoLayer")]
	public bool ContinuousTwoLayer { get; set; }

	[JsonProperty("SupportRatio")]
	public double SupportRatio { get; set; } = 0.25;

	[JsonProperty("BeamName")]
	public string BeamName { get; set; } = "DCN";

	[JsonProperty("BeamTopSpec")]
	public string BeamTopSpec { get; set; } = "2d16";

	[JsonProperty("BeamBotSpec")]
	public string BeamBotSpec { get; set; } = "2d16";

	[JsonProperty("BeamStirrupSpec")]
	public string BeamStirrupSpec { get; set; } = "d6a150";

	[JsonProperty("EnableDcnTopAddRebar")]
	public bool EnableDcnTopAddRebar { get; set; }

	[JsonProperty("DcnTopAddSpec")]
	public string DcnTopAddSpec { get; set; } = "2d16";

	[JsonProperty("EnableDcnBotAddRebar")]
	public bool EnableDcnBotAddRebar { get; set; }

	[JsonProperty("DcnBotAddSpec")]
	public string DcnBotAddSpec { get; set; } = "2d16";

	[JsonProperty("DcnSupportKind")]
	public string DcnSupportKind { get; set; } = "BEAM";

	[JsonProperty("DcnSupportWidthMm")]
	public double DcnSupportWidthMm { get; set; } = 200.0;

	[JsonProperty("DcnSupportHeightMm")]
	public double DcnSupportHeightMm { get; set; } = 350.0;

	[JsonProperty("DcnMcnCountMode")]
	public string DcnMcnCountMode { get; set; } = "AUTO";

	[JsonProperty("AnchorageFactor")]
	public double AnchorageFactor { get; set; } = 35.0;

	[JsonProperty("ShowPlanView")]
	public bool ShowPlanView { get; set; } = true;

	[JsonProperty("ShowBeamSection")]
	public bool ShowBeamSection { get; set; } = true;

	[JsonProperty("ShowScheduleTable")]
	public bool ShowScheduleTable { get; set; }

	[JsonProperty("BlockOffsetsMm")]
	public Dictionary<string, StairPlanPoint> BlockOffsetsMm { get; set; } = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	[JsonProperty("TagOffsetsMm")]
	public Dictionary<string, StairPlanPoint> TagOffsetsMm { get; set; } = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	[JsonProperty("TagPickOverridesMm")]
	public Dictionary<string, StairPlanPoint> TagPickOverridesMm { get; set; } = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	[JsonProperty("HiddenTagKeys")]
	public List<string> HiddenTagKeys { get; set; } = new List<string>();

	[JsonProperty("CustomTags")]
	public List<Stair2DCustomTagItem> CustomTags { get; set; } = new List<Stair2DCustomTagItem>();

	[JsonProperty("CustomDims")]
	public List<Stair2DCustomDimItem> CustomDims { get; set; } = new List<Stair2DCustomDimItem>();

	[JsonProperty("DimOffsetsMm")]
	public Dictionary<string, double> DimOffsetsMm { get; set; } = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	[JsonProperty("HiddenDimKeys")]
	public List<string> HiddenDimKeys { get; set; } = new List<string>();

	[JsonProperty("PlanElementOffsetsMm")]
	public Dictionary<string, StairPlanPoint> PlanElementOffsetsMm { get; set; } = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);

	[JsonProperty("DcnProfileMode")]
	public string DcnProfileMode { get; set; } = "AUTO";

	[JsonProperty("DcnPickedSectionBlockKey")]
	public string DcnPickedSectionBlockKey { get; set; } = string.Empty;

	[JsonProperty("CustomDcnSectionPointsLocal")]
	public List<StairPlanPoint> CustomDcnSectionPointsLocal { get; set; } = new List<StairPlanPoint>();

	[JsonProperty("CustomDcnSegments")]
	public List<Stair2DDcnSegment> CustomDcnSegments { get; set; } = new List<Stair2DDcnSegment>();

	[JsonProperty("RebarItemOverrides")]
	public Dictionary<string, Stair2DRebarItemOverride> RebarItemOverrides { get; set; } = new Dictionary<string, Stair2DRebarItemOverride>(StringComparer.OrdinalIgnoreCase);

	public Stair2DRebarConfig Clone()
	{
		Stair2DRebarConfig stair2DRebarConfig = new Stair2DRebarConfig
		{
			StairName = StairName,
			BottomFloorName = BottomFloorName,
			TopFloorName = TopFloorName,
			BottomElevM = BottomElevM,
			SectionScale = SectionScale,
			PlanScale = PlanScale,
			CoverMm = CoverMm,
			MainBotSpec = MainBotSpec,
			MainTopSpec = MainTopSpec,
			DistFlightSpec = DistFlightSpec,
			DistLandingSpec = DistLandingSpec,
			ContinuousTwoLayer = ContinuousTwoLayer,
			SupportRatio = SupportRatio,
			BeamName = BeamName,
			BeamTopSpec = BeamTopSpec,
			BeamBotSpec = BeamBotSpec,
			BeamStirrupSpec = BeamStirrupSpec,
			EnableDcnTopAddRebar = EnableDcnTopAddRebar,
			DcnTopAddSpec = DcnTopAddSpec,
			EnableDcnBotAddRebar = EnableDcnBotAddRebar,
			DcnBotAddSpec = DcnBotAddSpec,
			DcnSupportKind = DcnSupportKind,
			DcnSupportWidthMm = DcnSupportWidthMm,
			DcnSupportHeightMm = DcnSupportHeightMm,
			DcnMcnCountMode = DcnMcnCountMode,
			AnchorageFactor = AnchorageFactor,
			ShowPlanView = ShowPlanView,
			ShowBeamSection = ShowBeamSection,
			ShowScheduleTable = ShowScheduleTable,
			DcnProfileMode = DcnProfileMode,
			DcnPickedSectionBlockKey = DcnPickedSectionBlockKey
		};
		if (BlockOffsetsMm != null)
		{
			foreach (KeyValuePair<string, StairPlanPoint> item in BlockOffsetsMm)
			{
				if (item.Value != null)
				{
					stair2DRebarConfig.BlockOffsetsMm[item.Key] = new StairPlanPoint(item.Value.X, item.Value.Y);
				}
			}
		}
		if (TagOffsetsMm != null)
		{
			foreach (KeyValuePair<string, StairPlanPoint> item2 in TagOffsetsMm)
			{
				if (item2.Value != null)
				{
					stair2DRebarConfig.TagOffsetsMm[item2.Key] = new StairPlanPoint(item2.Value.X, item2.Value.Y);
				}
			}
		}
		if (TagPickOverridesMm != null)
		{
			foreach (KeyValuePair<string, StairPlanPoint> item3 in TagPickOverridesMm)
			{
				if (item3.Value != null)
				{
					stair2DRebarConfig.TagPickOverridesMm[item3.Key] = new StairPlanPoint(item3.Value.X, item3.Value.Y);
				}
			}
		}
		if (HiddenTagKeys != null)
		{
			stair2DRebarConfig.HiddenTagKeys.AddRange(HiddenTagKeys);
		}
		if (CustomTags != null)
		{
			foreach (Stair2DCustomTagItem customTag in CustomTags)
			{
				if (customTag != null)
				{
					stair2DRebarConfig.CustomTags.Add(customTag.Clone());
				}
			}
		}
		if (CustomDims != null)
		{
			foreach (Stair2DCustomDimItem customDim in CustomDims)
			{
				if (customDim != null)
				{
					stair2DRebarConfig.CustomDims.Add(customDim.Clone());
				}
			}
		}
		if (DimOffsetsMm != null)
		{
			foreach (KeyValuePair<string, double> item4 in DimOffsetsMm)
			{
				stair2DRebarConfig.DimOffsetsMm[item4.Key] = item4.Value;
			}
		}
		if (HiddenDimKeys != null)
		{
			stair2DRebarConfig.HiddenDimKeys.AddRange(HiddenDimKeys);
		}
		if (PlanElementOffsetsMm != null)
		{
			foreach (KeyValuePair<string, StairPlanPoint> item5 in PlanElementOffsetsMm)
			{
				if (item5.Value != null)
				{
					stair2DRebarConfig.PlanElementOffsetsMm[item5.Key] = new StairPlanPoint(item5.Value.X, item5.Value.Y);
				}
			}
		}
		if (CustomDcnSectionPointsLocal != null)
		{
			foreach (StairPlanPoint item6 in CustomDcnSectionPointsLocal)
			{
				if (item6 != null)
				{
					stair2DRebarConfig.CustomDcnSectionPointsLocal.Add(new StairPlanPoint(item6.X, item6.Y));
				}
			}
		}
		if (CustomDcnSegments != null)
		{
			foreach (Stair2DDcnSegment customDcnSegment in CustomDcnSegments)
			{
				if (customDcnSegment != null)
				{
					stair2DRebarConfig.CustomDcnSegments.Add(customDcnSegment.Clone());
				}
			}
		}
		if (RebarItemOverrides != null)
		{
			foreach (KeyValuePair<string, Stair2DRebarItemOverride> rebarItemOverride in RebarItemOverrides)
			{
				if (rebarItemOverride.Value != null)
				{
					stair2DRebarConfig.RebarItemOverrides[rebarItemOverride.Key] = rebarItemOverride.Value.Clone();
				}
			}
		}
		return stair2DRebarConfig;
	}

	public static string FormatTagPickKey(string tagKey, int pickIndex)
	{
		return $"{tagKey}#{pickIndex}";
	}

	public StairPlanPoint GetTagPickOverride(string tagKey, int pickIndex = 0)
	{
		if (string.IsNullOrWhiteSpace(tagKey) || TagPickOverridesMm == null)
		{
			return null;
		}
		string key = FormatTagPickKey(tagKey, pickIndex);
		if (!TagPickOverridesMm.TryGetValue(key, out var value) || value == null)
		{
			if (pickIndex == 0 && TagPickOverridesMm.TryGetValue(tagKey, out var value2) && value2 != null)
			{
				return value2;
			}
			return null;
		}
		return value;
	}

	public bool IsDimHidden(string dimKey)
	{
		if (string.IsNullOrWhiteSpace(dimKey) || HiddenDimKeys == null)
		{
			return false;
		}
		for (int i = 0; i < HiddenDimKeys.Count; i++)
		{
			if (string.Equals(HiddenDimKeys[i], dimKey, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public double GetDimOffset(string dimKey)
	{
		if (string.IsNullOrWhiteSpace(dimKey) || DimOffsetsMm == null)
		{
			return 0.0;
		}
		if (DimOffsetsMm.TryGetValue(dimKey, out var value))
		{
			return value;
		}
		return 0.0;
	}

	public Stair2DRebarItemOverride GetRebarItemOverride(string key)
	{
		if (string.IsNullOrWhiteSpace(key) || RebarItemOverrides == null)
		{
			return null;
		}
		if (!RebarItemOverrides.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public StairPlanPoint GetPlanElementOffset(string elemKey)
	{
		if (string.IsNullOrWhiteSpace(elemKey) || PlanElementOffsetsMm == null)
		{
			return new StairPlanPoint(0.0, 0.0);
		}
		if (!PlanElementOffsetsMm.TryGetValue(elemKey, out var value) || value == null)
		{
			return new StairPlanPoint(0.0, 0.0);
		}
		return value;
	}

	public void SetPlanElementOffset(string elemKey, double dxMm, double dyMm)
	{
		if (!string.IsNullOrWhiteSpace(elemKey))
		{
			if (PlanElementOffsetsMm == null)
			{
				PlanElementOffsetsMm = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
			}
			PlanElementOffsetsMm[elemKey] = new StairPlanPoint(dxMm, dyMm);
		}
	}

	public StairPlanPoint GetBlockOffset(string blockKey)
	{
		if (string.IsNullOrWhiteSpace(blockKey) || BlockOffsetsMm == null)
		{
			return new StairPlanPoint(0.0, 0.0);
		}
		if (BlockOffsetsMm.TryGetValue(blockKey, out var value) && value != null)
		{
			return value;
		}
		return new StairPlanPoint(0.0, 0.0);
	}

	public void SetBlockOffset(string blockKey, double dxMm, double dyMm)
	{
		if (!string.IsNullOrWhiteSpace(blockKey))
		{
			if (BlockOffsetsMm == null)
			{
				BlockOffsetsMm = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
			}
			BlockOffsetsMm[blockKey] = new StairPlanPoint(dxMm, dyMm);
		}
	}

	public StairPlanPoint GetTagOffset(string tagKey)
	{
		if (string.IsNullOrWhiteSpace(tagKey) || TagOffsetsMm == null)
		{
			return new StairPlanPoint(0.0, 0.0);
		}
		if (!TagOffsetsMm.TryGetValue(tagKey, out var value) || value == null)
		{
			return new StairPlanPoint(0.0, 0.0);
		}
		return value;
	}

	public void SetTagOffset(string tagKey, double dxMm, double dyMm)
	{
		if (!string.IsNullOrWhiteSpace(tagKey))
		{
			if (TagOffsetsMm == null)
			{
				TagOffsetsMm = new Dictionary<string, StairPlanPoint>(StringComparer.OrdinalIgnoreCase);
			}
			TagOffsetsMm[tagKey] = new StairPlanPoint(dxMm, dyMm);
		}
	}

	public bool IsTagHidden(string tagKey)
	{
		if (string.IsNullOrWhiteSpace(tagKey) || HiddenTagKeys == null)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < HiddenTagKeys.Count)
			{
				if (string.Equals(HiddenTagKeys[num], tagKey, StringComparison.OrdinalIgnoreCase))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		return true;
	}

	public void HideTag(string tagKey)
	{
		if (!string.IsNullOrWhiteSpace(tagKey))
		{
			if (HiddenTagKeys == null)
			{
				HiddenTagKeys = new List<string>();
			}
			if (!IsTagHidden(tagKey))
			{
				HiddenTagKeys.Add(tagKey);
			}
		}
	}

	public void ResetTagCustomizations()
	{
		TagOffsetsMm?.Clear();
		TagPickOverridesMm?.Clear();
		HiddenTagKeys?.Clear();
		CustomTags?.Clear();
		CustomDims?.Clear();
		DimOffsetsMm?.Clear();
		HiddenDimKeys?.Clear();
		PlanElementOffsetsMm?.Clear();
		RebarItemOverrides?.Clear();
	}

	public static void ParseSpacingSpec(string spec, int defaultDia, double defaultSpacing, out int diaMm, out double spacingMm)
	{
		diaMm = defaultDia;
		spacingMm = defaultSpacing;
		if (string.IsNullOrWhiteSpace(spec))
		{
			return;
		}
		Match match = Regex.Match(spec.Trim(), "(\\d+)\\s*[aA@/-]\\s*(\\d+(?:\\.\\d+)?)");
		if (match.Success)
		{
			if (int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 6 && result <= 40)
			{
				diaMm = result;
			}
			if (double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2) && !(result2 < 30.0) && result2 <= 500.0)
			{
				spacingMm = result2;
			}
		}
	}

	public static void ParseCountSpec(string spec, int defaultCount, int defaultDia, out int count, out int diaMm)
	{
		count = defaultCount;
		diaMm = defaultDia;
		if (string.IsNullOrWhiteSpace(spec))
		{
			return;
		}
		Match match = Regex.Match(spec.Trim(), "(\\d+)\\s*[dDØøtTΦ]\\s*(\\d+)");
		if (match.Success)
		{
			if (int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result >= 1 && result <= 20)
			{
				count = result;
			}
			if (int.TryParse(match.Groups[2].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && result2 >= 6 && result2 <= 40)
			{
				diaMm = result2;
			}
		}
	}

	internal static bool cLWArQrLQmf1n2ORxBeg()
	{
		return GXQIX6rLwJY7CTTQmVDo == null;
	}
}
