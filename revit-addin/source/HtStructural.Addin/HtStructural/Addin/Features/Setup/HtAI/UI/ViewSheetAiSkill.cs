using System;
using System.Collections.Generic;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class ViewSheetAiSkill : IAiSkill
{
	private static object yolsGHwuzeg85IH8wnXN;

	public string SkillKey => "viewsheet";

	public string DisplayName => "Trinh bay Ban ve & ViewSheet";

	public string Description => "Doi ten View theo Mark dam/cot, Auto Dim mat cat, Auto Tag thep va sap xep Sheet.";

	public List<AiPromptChip> EjBhGjgk5CF()
	{
		return new List<AiPromptChip>
		{
			new AiPromptChip("+ Doi ten View theo Mark", "Quet cac View mat cat doc dam va doi ten theo Mark chuan"),
			new AiPromptChip("+ Auto Dim mat cat", "Tu dong dat chuoi Dim dinh vi dam va luoi truc tren View hien hanh"),
			new AiPromptChip("+ Auto Tag thep", "Gan Tag thep chu, thep dai va thep gia cuong tu dong"),
			new AiPromptChip("+ Tao Sheet moi", "Tao Sheet A1 va tu dong can giua Viewport dam")
		};
	}

	public string HQghGNccTkq()
	{
		return "Ban la Chuyen gia Trinh bay Ban ve Revit. Ho tro quy tac dat ten View, tranh hau to _1, Auto Dim, Auto Tag cot thep va can giua Viewport tren ban ve.";
	}

	public bool eMhhGcQm3b5(string string_0)
	{
		return string_0.StartsWith("viewsheet_", StringComparison.OrdinalIgnoreCase);
	}

	public string DVxhGTQGbnb(UIApplication uiapplication_0, string string_0, string string_1)
	{
		return "Da xu ly tac vu Ban ve & ViewSheet: " + string_0;
	}

	internal static bool DlToXqw1V4UrAOEkEO8K()
	{
		return yolsGHwuzeg85IH8wnXN == null;
	}
}
