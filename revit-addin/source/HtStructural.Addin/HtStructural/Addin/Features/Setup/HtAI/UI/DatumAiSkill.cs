using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class DatumAiSkill : IAiSkill
{
	internal static object uXQE6bw1efuy9InW6Fna;

	public string SkillKey => "datum";

	public string DisplayName => "He luoi - Cao trinh - View";

	public string Description => "Tao nhanh he luoi truc, cao trinh Level va Floor Plan / Ceiling Plan tu Level.";

	public List<AiPromptChip> EjBhGjgk5CF()
	{
		return new List<AiPromptChip>
		{
			new AiPromptChip("+ He luoi truc", "Tao he luoi truc 3 nhip X 6000mm va 4 nhip Y 4000mm"),
			new AiPromptChip("+ Cao trinh tang", "Tao cac cao trinh tang T1 cao 0mm, T2-T4 moi tang cao 3600mm"),
			new AiPromptChip("+ View tu Level", "Tao cac Floor Plan con thieu tu toan bo Level hien co"),
			new AiPromptChip("+ MCD dam", "Tao view mat cat doc cho cac dam dang chon theo nhom dong truc X/Y")
		};
	}

	public string HQghGNccTkq()
	{
		return "Ban la Chuyen gia Dung mo hinh Datum Revit. Khi can tao luoi truc, goi revit_create_grids voi x_count/x_spacing_mm hoac x_spacings_mm (tuong tu Y). Khi can tao tang, goi revit_create_levels voi levels[{name, elevation_mm}] hoac count + story_height_mm. Khi can tao mat bang, goi revit_create_views_from_levels voi view_type floor/ceiling/both. Khi can tao mat cat doc dam, goi revit_create_beam_mcd_views (dam dang chon hoac beam_ids, direction X/Y/both), dat ten theo quy tac CHI TIET DAM {Mark}. Don vi dau vao luon la mm.";
	}

	public bool eMhhGcQm3b5(string string_0)
	{
		return string_0.StartsWith("datum_", StringComparison.OrdinalIgnoreCase);
	}

	public string DVxhGTQGbnb(UIApplication uiapplication_0, string string_0, string string_1)
	{
		try
		{
			Document document = uiapplication_0?.ActiveUIDocument?.Document;
			if (document == null)
			{
				return "Khong co tai lieu Revit nao dang mo.";
			}
			JObject jObject = ((!string.IsNullOrWhiteSpace(string_1) && string_1.Trim().StartsWith("{")) ? JObject.Parse(string_1) : new JObject());
			string result;
			using (Transaction transaction = new Transaction(document, "HT-AI Datum: " + string_0))
			{
				transaction.Start();
				JObject jobject_;
				if (string_0.Equals("datum_create_grids", StringComparison.OrdinalIgnoreCase))
				{
					result = GridLevelMcpTools.XPaLz96RU6a(document, jObject, out jobject_);
				}
				else if (string_0.Equals("datum_create_levels", StringComparison.OrdinalIgnoreCase))
				{
					result = GridLevelMcpTools.tWJLzx9VOpD(document, jObject, out jobject_);
				}
				else if (!string_0.Equals("datum_create_views", StringComparison.OrdinalIgnoreCase))
				{
					if (!string_0.Equals("datum_create_beam_mcd", StringComparison.OrdinalIgnoreCase))
					{
						return "Da ghi nhan tac vu Datum: " + string_0;
					}
					McpToolResult mcpToolResult = new McpToolResult
					{
						Data = new JObject()
					};
					BeamMcdViewMcpTools.Ro9LzJxuEjf(jObject, uiapplication_0, document, mcpToolResult);
					if (!mcpToolResult.Success)
					{
						throw new InvalidOperationException(mcpToolResult.Error ?? "Khong tao duoc view MCD.");
					}
					result = ((mcpToolResult.Data["message"] == null) ? "Da tao view MCD dam." : mcpToolResult.Data["message"].ToString());
				}
				else
				{
					result = GridLevelMcpTools.NrVLzmlcm5t(document, jObject, out jobject_);
				}
				transaction.Commit();
			}
			return result;
		}
		catch (Exception ex)
		{
			return "Loi Datum " + string_0 + ": " + ex.Message;
		}
	}

	internal static bool QJtYhAw1lwBFFCLh2DJQ()
	{
		return uXQE6bw1efuy9InW6Fna == null;
	}
}
