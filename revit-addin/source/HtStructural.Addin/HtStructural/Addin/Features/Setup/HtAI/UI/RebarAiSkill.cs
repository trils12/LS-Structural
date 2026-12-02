using System;
using System.Collections.Generic;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class RebarAiSkill : IAiSkill
{
	private static object nbVWGNwuA1gJDM3EQtEb;

	public string SkillKey => "rebar";

	public string DisplayName => "Cot thep (Dam, Cot, San, Vach, Mong)";

	public string Description => "Bo tri thep chu, thep dai, uon neo va thep gia cuong cho cac cau kien be tong.";

	public List<AiPromptChip> EjBhGjgk5CF()
	{
		return new List<AiPromptChip>
		{
			new AiPromptChip("+ Thep Dam", "Bo tri thep dam lien tuc dam 200x400 nhip 6m"),
			new AiPromptChip("+ Thep Cot", "Bo tri thep cot C1 tiet dien 400x400 noi so le"),
			new AiPromptChip("+ Thep San", "Bo tri thep san D10a150 lop duoi va mu goi dam"),
			new AiPromptChip("+ Thep Vach", "Bo tri thep dung vach D12a200 kem dai C chong phinh"),
			new AiPromptChip("+ Mong coc", "Bo tri thep dai mong coc D16a150 2 phuong")
		};
	}

	public string HQghGNccTkq()
	{
		return "Ban la Chuyen gia Bo tri Thep HtStructural. Khi duoc yeu cau bo tri thep dam, cot, san, vach, mong, hay tinh toan dien tich As hop ly theo TCVN 5574:2018, de xuat duong kinh phi va buoc thep hop ly. Doi voi Mong Coc / Mong Be: uu tien dung bo cong cu kep revit_foundation_v1_* (revit_foundation_v1_inspect / revit_foundation_v1_introspect -> revit_foundation_v1_quick_layout / revit_foundation_v1_detail_layers / revit_foundation_v1_mutate -> revit_foundation_v1_manage_3d_rebar -> revit_foundation_v1_export_shop_drawing hoac revit_foundation_v1_execute); ho tro nap ket qua tinh toan tu .htpile / HT-Analysis (design_source), sinh gia cuong vung dau coc va xuat ban ve Revit 3D Sheet / Drafting / AutoCAD Iso_HT.dwg / Excel.";
	}

	public bool eMhhGcQm3b5(string string_0)
	{
		return string_0.StartsWith("rebar_", StringComparison.OrdinalIgnoreCase);
	}

	public string DVxhGTQGbnb(UIApplication uiapplication_0, string string_0, string string_1)
	{
		if (string_0.Equals("rebar_open_tool", StringComparison.OrdinalIgnoreCase))
		{
			return "De ve thep dam: Vui long chon cac Dam tren mat bang va bam nut 'Ve Thep Dam' tren Ribbon!";
		}
		if (!string_0.Equals("rebar_apply_beam", StringComparison.OrdinalIgnoreCase))
		{
			return "Da dong bo du lieu thep: " + string_0;
		}
		return "Da ghi nhan phuong an thep dam toi uu (2D20+2D22 goi, 3D20 nhip, dai D8a100/200)!";
	}

	internal static bool yHKGQLwuFi9PoXs0oy6t()
	{
		return nbVWGNwuA1gJDM3EQtEb == null;
	}
}
