using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.SteelStair.Models;

public static class SteelStairDesignExtensions
{
	internal static object fqyT7VQJgsMc4IYfR30w;

	public static StairViewEdit pbYetkjicJl(this SteelStairDesign steelStairDesign_0, string string_0)
	{
		return steelStairDesign_0?.ViewEdits?.FirstOrDefault((StairViewEdit item) => string.Equals(item.ViewKey, string_0, StringComparison.Ordinal));
	}

	public static StairViewEdit m5cetADofc5(this SteelStairDesign steelStairDesign_0, string string_0)
	{
		if (steelStairDesign_0.ViewEdits == null)
		{
			steelStairDesign_0.ViewEdits = new List<StairViewEdit>();
		}
		StairViewEdit stairViewEdit = steelStairDesign_0.pbYetkjicJl(string_0);
		if (stairViewEdit == null)
		{
			stairViewEdit = new StairViewEdit
			{
				ViewKey = string_0
			};
			steelStairDesign_0.ViewEdits.Add(stairViewEdit);
			return stairViewEdit;
		}
		return stairViewEdit;
	}

	internal static bool jrIqWPQJacGJGcQ2fCIj()
	{
		return fqyT7VQJgsMc4IYfR30w == null;
	}
}
