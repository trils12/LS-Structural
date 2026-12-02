using System;
using System.Collections.Generic;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class ModelingAiSkill : IAiSkill
{
	private static object EYjE1Cw1s4itMlEG0seY;

	public string SkillKey => "modeling";

	public string DisplayName => "Mo hinh hoa & CAD (CAD2D, Dan thep, Lien ket)";

	public string Description => "Chuyen CAD sang ETABS, sinh Dan thep, lap mo hinh Lien ket bu long va ban ma.";

	public List<AiPromptChip> EjBhGjgk5CF()
	{
		return new List<AiPromptChip>
		{
			new AiPromptChip("+ Quet CAD to ETABS", "Doc cac layer cot dam tu ban ve CAD va dung so do tinh"),
			new AiPromptChip("+ Sinh Dan thep", "Tao dan thep hinh tam giac nhip 18m thep hop SHS"),
			new AiPromptChip("+ Lien ket Bulong", "Tao lien ket mat bich dam-cot bu long cuong do cao 8.8")
		};
	}

	public string HQghGNccTkq()
	{
		return "Ban la Chuyen gia Mo hinh CAD va Lien ket thep HtStructural. Ho tro nhan dien layer CAD, dong bo node toa do va kiem toan lien ket thep TCVN 5575.";
	}

	public bool eMhhGcQm3b5(string string_0)
	{
		return string_0.StartsWith("modeling_", StringComparison.OrdinalIgnoreCase);
	}

	public string DVxhGTQGbnb(UIApplication uiapplication_0, string string_0, string string_1)
	{
		return "Da xu ly mo hinh: " + string_0;
	}

	internal static bool x1nyO6w1HjdmoFHH9hoD()
	{
		return EYjE1Cw1s4itMlEG0seY == null;
	}
}
