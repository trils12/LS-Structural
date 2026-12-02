using System;
using System.Collections.Generic;
using Autodesk.Revit.UI;
using Newtonsoft.Json.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public class FemAiSkill : IAiSkill
{
	internal static object f68LxxwudSaev3eo2fau;

	public string SkillKey => "fem";

	public string DisplayName => "Phan tich Ket cau & FEM 3D";

	public string Description => "Dung mo hinh khung vach 3D chuan ETABS, gan tai gio TCVN 2737:2023 (dam bien / tam cung), dong dat, to hop va giai FEM.";

	public List<AiPromptChip> EjBhGjgk5CF()
	{
		return new List<AiPromptChip>
		{
			new AiPromptChip("Lên Khung & Gán Tải từ Mặt Bằng KT", "Phan tich mat bang kien truc dinh kem bang fem_analyze_arch_plan_context, kiem dinh chuoi dim va tai trong qua fem_generate_structural_skeleton_from_arch (mode='preview'), sau do dung mo hinh 3D FEM hoan chinh va cau hinh to hop TCVN"),
			new AiPromptChip("+ Dung khung 3D V2", "Dung mo hinh khung 3D 4 nhip X 6m, 2 nhip Y 5m, 4 tang cao 3.6m bang fem_build_model"),
			new AiPromptChip("+ Gio dam bien TCVN", "Tinh va gan tai gio TCVN 2737:2023 vung II-B len dam bien (assign_mode='perimeter_beams') kem sinh to hop"),
			new AiPromptChip("+ Gio tam cung TCVN", "Gan tam cung Rigid Diaphragm va gan tai gio TCVN 2737:2023 vao tam san kem lech tam ngau nhien (assign_mode='diaphragm_center')"),
			new AiPromptChip("+ Giai FEM & Thep", "Kiem tra fem_validate_model, giai fem_run_analysis va tinh cot thep TCVN 5574:2018")
		};
	}

	public string HQghGNccTkq()
	{
		return "Ban dang o Che do Chuyen gia 3D FEM HT-Analysis (chuan ETABS, don vi toa do/nhip/cao trinh la MET m, kich thuoc tiet dien b x h va day san/vach la mm, tai trong la kN, kN/m, kN/m2, kNm). QUY TAC BAT BUOC TRONG MODULE FEM 3D: (1) CHI DUNG BO CONG CU V2 FEM: Goi fem_get_model hoac fem_get_modeling_guide de nam ro luoi/tang/tiet dien hien co; dung hinh bang fem_build_model hoac fem_define_grids_and_levels -> fem_define_material -> fem_define_section -> fem_add_columns / fem_add_beams / fem_add_slabs / fem_add_walls / fem_add_openings -> fem_assign_section / fem_assign_supports / fem_assign_releases / fem_assign_diaphragm (TUYET DOI KHONG goi revit_create_wall, revit_create_grids, revit_create_levels hay cac lenh v1 cu fem_add_column/fem_add_beam/fem_add_slab). (2) QUY TRINH TAI TRONG, GIO & DONG DAT TU DONG: Dinh nghia truong hop tai bang fem_define_load_case (nature: 'Dead'|'SDL'|'Wall'|'Live'|'RoofLive'|'Wind'|'Seismic'|'Other'); gan tai thanh bang fem_assign_frame_loads (uniform/trapezoidal/partial/point, ho tro gravity_z/global_x/global_y/local, perimeter_only); gan tai san/vach bang fem_assign_area_loads; gan tai nut bang fem_assign_joint_loads. (3) TAI GIO TCVN 2737:2023 CHUAN ETABS: Goi truc tiep fem_assign_wind_tcvn voi assign_mode='perimeter_beams' (tu dong nhan dien dam bien va gan tai gio don/hut 4 huong WindX+, WindX-, WindY+, WindY-) HOAC assign_mode='diaphragm_center' (ket hop fem_assign_diaphragm mode='Rigid' de gan luc ngang Fx, Fy va momen xoan ngau nhien Mz = +-0.10*B*F tai tam cung tung tang); hoac gan bang tay qua fem_assign_story_diaphragm_loads; tai dong dat TCVN 9386 goi fem_assign_seismic_tcvn. (4) TO HOP, KIEM TRA & GIAI NOI LUC TU DONG DA BUOC: Goi fem_generate_auto_combos (TCVN 2737:2023 day du SW + SDL + WALL + LIVE + 4 huong GIO + DONG DAT + BAO_ULS/BAO_SLS) hoac fem_add_load_combo -> fem_get_assigned_loads / fem_validate_model -> fem_run_analysis / fem_run_modal_analysis -> fem_get_beam_forces / fem_get_column_forces / fem_get_pier_forces / fem_get_reactions / fem_calculate_rebar. (5) QUY TRINH MAT BANG KIEN TRUC -> KHUNG KET CAU & TAI TRONG: Khi User gui ban ve mat bang kien truc (PDF/Anh/mo ta phong), LUON goi fem_analyze_arch_plan_context truoc (co the truyen cropRegionJson [x1,y1,x2,y2] neu chuoi dim nho) de lay bang tai TCVN 2737:2023, bang tuong VN va JSON template; kiem tra tong chuoi dim con vs dim tong (bao ngay neu lech > 20mm); dinh huong cot chieu cao h om theo tuong (wall_direction 'X' hoac 'Y'); tinh tai tuong rong q_wall = q_unit*(H_tang - h_dam)*(1 - ty_le_cua), vach tren san va phan luc cau thang; goi fem_generate_structural_skeleton_from_arch voi mode='preview' de trinh bay bang kiem dinh truoc khi dung mode='build'. (6) QUY TAC TO HOP THIET KE ULS/SLS (TCVN 5574:2018): Goi fem_configure_design_combos de kiem tra/tu dong chon to hop dung ky thuat: COT & VACH (COLUMN_WALL) va tat ca MONG (SINGLE_FOOTING, PILE_CAP, STRIP_FOOTING, FOUNDATION_BEAM) BAT BUOC chon to hop dong thoi UCOMBO*/SPECIAL va BO CHON BAO_ULS/Envelope (tranh mat cap N-Mx-My dong thoi); DAM & SAN chon UCOMBO* (hoac BAO_ULS chi khi khong co UCOMBO le) cho ULS, va dong thoi TTTX_TTTT (ngan han a_crc<=0.4mm, vong tuc thoi) + TTTX_TTDH (dai han a_crc<=0.3mm, vong tu bien <=L/200) cho SLS; MONG SLS dung SCOMBO*/TTTX_* voi gamma_f=1.0.";
	}

	public bool eMhhGcQm3b5(string string_0)
	{
		return string_0.StartsWith("fem_", StringComparison.OrdinalIgnoreCase);
	}

	public string DVxhGTQGbnb(UIApplication uiapplication_0, string string_0, string string_1)
	{
		if (string_0.Equals("fem_open_tool", StringComparison.OrdinalIgnoreCase) || string_0.Equals("fem_open_window", StringComparison.OrdinalIgnoreCase))
		{
			HtAnalysisSession.o34N1Sw9EPX(uiapplication_0);
			return "Da mo cua so 3D FEM HT-Analysis!";
		}
		if (!string_0.Equals("fem_create_frame", StringComparison.OrdinalIgnoreCase))
		{
			return "Da thuc thi lenh FEM 3D: " + string_0;
		}
		HtAnalysisSession.o34N1Sw9EPX(uiapplication_0);
		HtFemEngine htFemEngine = HtAnalysisSession.IowN12jq6hx();
		double num = 5.0;
		double num2 = 20.0;
		double double_ = 3.6;
		double double_2 = 2.0;
		double double_3 = 1.3;
		double double_4 = 1.5;
		int num3 = 3;
		bool flag = false;
		if (!string.IsNullOrEmpty(string_1) && string_1.Trim().StartsWith("{"))
		{
			try
			{
				JObject jObject = JObject.Parse(string_1);
				if (jObject["width"] != null)
				{
					num = jObject.Value<double>("width");
				}
				if (jObject["length"] != null)
				{
					num2 = jObject.Value<double>("length");
				}
				if (jObject["stories"] != null)
				{
					num3 = jObject.Value<int>("stories");
				}
				if (jObject["story_height"] != null)
				{
					double_ = jObject.Value<double>("story_height");
				}
				if (jObject["wall_load"] != null)
				{
					double_2 = jObject.Value<double>("wall_load");
				}
				if (jObject["dead_load"] != null)
				{
					double_3 = jObject.Value<double>("dead_load");
				}
				if (jObject["live_load"] != null)
				{
					double_4 = jObject.Value<double>("live_load");
				}
				flag = true;
			}
			catch
			{
			}
		}
		if (!flag)
		{
			htFemEngine.WEvN5wLwsl7(num3);
		}
		else
		{
			htFemEngine.bfmN5QqGmTR(num, num2, num3, double_, double_2, double_3, double_4);
		}
		HTAnalysisViewModel activeInstance = HTAnalysisViewModel.ActiveInstance;
		if (activeInstance == null)
		{
			HtAnalysisSession.T20N1I8wc0c();
		}
		else
		{
			activeInstance.ModelMode = ((!flag) ? "4story" : "custom");
			activeInstance.LuQNp6Z308o();
		}
		if (flag)
		{
			return $"Da tao mo hinh khung {num3} tang ({num}x{num2}m) trong HT-Analysis 3D!";
		}
		return "Da tao mo hinh khung 4 tang nhip 6x4m trong HT-Analysis 3D!";
	}

	internal static bool V4hKTGwupoJn7dDdSFep()
	{
		return f68LxxwudSaev3eo2fau == null;
	}
}
