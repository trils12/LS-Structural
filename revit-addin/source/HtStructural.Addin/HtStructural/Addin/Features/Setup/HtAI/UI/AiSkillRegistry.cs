using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class AiSkillRegistry
{
	private static readonly Lazy<AiSkillRegistry> dCCLugaVB15;

	private readonly ConcurrentDictionary<string, IAiSkill> Y2mLuaJVYQS = new ConcurrentDictionary<string, IAiSkill>(StringComparer.OrdinalIgnoreCase);

	internal static object o0Yvclwu4V7XC3f1HSvG;

	public static AiSkillRegistry Instance => dCCLugaVB15.Value;

	private AiSkillRegistry()
	{
		vaZLuqRMMOm();
	}

	public void dISLuu6cZLO(IAiSkill iAiSkill_0)
	{
		if (iAiSkill_0 != null && !string.IsNullOrWhiteSpace(iAiSkill_0.SkillKey))
		{
			Y2mLuaJVYQS[iAiSkill_0.SkillKey] = iAiSkill_0;
		}
	}

	public IReadOnlyList<IAiSkill> b8hLu1oiGZ4()
	{
		return Y2mLuaJVYQS.Values.ToList();
	}

	public IAiSkill? gEDLu7uW4BR(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Y2mLuaJVYQS.TryGetValue(string_0, out var value);
			return value;
		}
		return null;
	}

	public string nRJLuOjP1f4(UIApplication uiapplication_0, string string_0, string string_1)
	{
		foreach (IAiSkill value in Y2mLuaJVYQS.Values)
		{
			if (value.eMhhGcQm3b5(string_0))
			{
				return value.DVxhGTQGbnb(uiapplication_0, string_0, string_1);
			}
		}
		return "Khong tim thay module xu ly hanh dong: " + string_0;
	}

	private void vaZLuqRMMOm()
	{
		dISLuu6cZLO(new RebarAiSkill());
		dISLuu6cZLO(new FemAiSkill());
		dISLuu6cZLO(new ViewSheetAiSkill());
		dISLuu6cZLO(new DatumAiSkill());
		dISLuu6cZLO(new ModelingAiSkill());
		dISLuu6cZLO(new TcvnAiSkill());
	}

	static AiSkillRegistry()
	{
		dCCLugaVB15 = new Lazy<AiSkillRegistry>(() => new AiSkillRegistry());
	}

	internal static bool i4X6BBwuoA1bmyVv5wlj()
	{
		return o0Yvclwu4V7XC3f1HSvG == null;
	}
}
