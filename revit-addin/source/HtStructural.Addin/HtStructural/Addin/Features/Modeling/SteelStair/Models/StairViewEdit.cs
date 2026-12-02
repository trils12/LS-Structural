using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public sealed class StairViewEdit
{
	private static object mSsNQqQJ70iIyKrqYpX5;

	public string ViewKey { get; set; } = string.Empty;

	public List<StairAnnotationOverride> Overrides { get; set; } = new List<StairAnnotationOverride>();

	public List<StairManualAnnotation> Manual { get; set; } = new List<StairManualAnnotation>();

	public double BlockDx { get; set; }

	public double BlockDy { get; set; }

	public List<string> HiddenCategories { get; set; } = new List<string>();

	public double SectionCutOffsetMm { get; set; }

	public double SectionDepthMm { get; set; }

	public double? CropMinX { get; set; }

	public double? CropMinY { get; set; }

	public double? CropMaxX { get; set; }

	public double? CropMaxY { get; set; }

	public bool HasCrop
	{
		get
		{
			if (CropMinX.HasValue && CropMinY.HasValue && CropMaxX.HasValue)
			{
				return CropMaxY.HasValue;
			}
			return false;
		}
	}

	public bool IsEmpty
	{
		get
		{
			if ((Overrides != null && Overrides.Count != 0) || (Manual != null && Manual.Count != 0) || (HiddenCategories != null && HiddenCategories.Count != 0) || !(Math.Abs(SectionCutOffsetMm) < 1E-06) || !(Math.Abs(SectionDepthMm) < 1E-06) || HasCrop || !(Math.Abs(BlockDx) < 1E-06))
			{
				return false;
			}
			return Math.Abs(BlockDy) < 1E-06;
		}
	}

	public bool IsCategoryHidden(string category)
	{
		if (HiddenCategories != null)
		{
			return HiddenCategories.Contains(category);
		}
		return false;
	}

	public StairAnnotationOverride Find(string key)
	{
		return Overrides?.FirstOrDefault((StairAnnotationOverride item) => string.Equals(item.Key, key, StringComparison.Ordinal));
	}

	public StairAnnotationOverride GetOrAdd(string key)
	{
		StairAnnotationOverride stairAnnotationOverride = Find(key);
		if (stairAnnotationOverride != null)
		{
			return stairAnnotationOverride;
		}
		stairAnnotationOverride = new StairAnnotationOverride
		{
			Key = key
		};
		Overrides.Add(stairAnnotationOverride);
		return stairAnnotationOverride;
	}

	internal static bool weDOmSQJOxAiMlr2Ow2g()
	{
		return mSsNQqQJ70iIyKrqYpX5 == null;
	}
}
