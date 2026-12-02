using System;
using System.Collections.Generic;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class TcvnAiSkill : IAiSkill
{
	internal static object viHN9Fw1L9yWeucptr3o;

	public string SkillKey => "tcvn";

	public string DisplayName => "Kiem toan Tieu chuan TCVN";

	public string Description => "Kiem toan be rong vet nut, do vong dai han dam theo TCVN 5574:2018 va khang chan 9386.";

	public List<AiPromptChip> EjBhGjgk5CF()
	{
		return new List<AiPromptChip>
		{
			new AiPromptChip("+ Do vong dam", "Kiem toan do vong dai han dam BTCT nhip 7m theo TCVN 5574:2018"),
			new AiPromptChip("+ Be rong nut acrc", "Tinh acrc theo muc 8.2.2 TCVN 5574:2018 khong che <= 0.3mm"),
			new AiPromptChip("+ Khang chan P-Delta", "Kiem tra he so do nhay P-Delta theo TCVN 9386:2025")
		};
	}

	public string HQghGNccTkq()
	{
		return "Ban la Chuyen gia Kiem toan Tieu chuan Xay dung Viet Nam (TCVN 5574:2018, TCVN 2737:2023, TCVN 9386). Luon trinh bay cong thuc ro rang, he so an toan va ket luan PASS/FAIL.";
	}

	public bool eMhhGcQm3b5(string string_0)
	{
		return string_0.StartsWith("tcvn_", StringComparison.OrdinalIgnoreCase);
	}

	public string DVxhGTQGbnb(UIApplication uiapplication_0, string string_0, string string_1)
	{
		return "Da hoan tat kiem toan TCVN: " + string_0;
	}

	internal static bool NasBMjw1CF4Q4wX4p1gY()
	{
		return viHN9Fw1L9yWeucptr3o == null;
	}
}
