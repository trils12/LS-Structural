using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

internal static class RC2DAssemblyPlacer
{
	internal static object Me9Icow5NLLs8isRgoxB;

	public static void NkWL2p3U5w9(RC2DFamilyBuilder bspdg2L2DR33L1kC3r33_0, RC2DBeamSectionModel rC2DBeamSectionModel_0, Func<string, FamilySymbol> func_0)
	{
		RC2DLengthExpr rC2DLengthExpr = bspdg2L2DR33L1kC3r33_0.Length("HT_B", rC2DBeamSectionModel_0.B);
		bspdg2L2DR33L1kC3r33_0.Length("HT_H", rC2DBeamSectionModel_0.H);
		RC2DLengthExpr rC2DLengthExpr2 = bspdg2L2DR33L1kC3r33_0.Length("HT_Cover", rC2DBeamSectionModel_0.Cover);
		RC2DLengthExpr rC2DLengthExpr3 = bspdg2L2DR33L1kC3r33_0.Length("RC2D_Tie_Dia", rC2DBeamSectionModel_0.TieDia);
		bspdg2L2DR33L1kC3r33_0.Length("RC2D_Tie_Radius", rC2DBeamSectionModel_0.Radius);
		bspdg2L2DR33L1kC3r33_0.Length("RC2D_Tie_StartHook_Length", rC2DBeamSectionModel_0.HookLength);
		bspdg2L2DR33L1kC3r33_0.Length("RC2D_Tie_EndHook_Length", rC2DBeamSectionModel_0.Tie.Number("HT_Hook_End_Length", rC2DBeamSectionModel_0.HookLength));
		bspdg2L2DR33L1kC3r33_0.Number("RC2D_Tie_StartHook_Angle", RC2DParameterValidator.Hook(rC2DBeamSectionModel_0.Tie, "Start"));
		bspdg2L2DR33L1kC3r33_0.Number("RC2D_Tie_EndHook_Angle", RC2DParameterValidator.Hook(rC2DBeamSectionModel_0.Tie, "End"));
		bspdg2L2DR33L1kC3r33_0.SetText("HT_Profile_ID", rC2DBeamSectionModel_0.Profile.Id);
		bspdg2L2DR33L1kC3r33_0.SetText("HT_Host_Category", "BEAM");
		bspdg2L2DR33L1kC3r33_0.SetText("HT_Data_Version", "3.0.0");
		FamilyInstance familyInstance = bspdg2L2DR33L1kC3r33_0.ocoL20R31hO(func_0("SEC_RECT"), new RC2DPointExpr(RC2DLengthExpr.Length(0.0), RC2DLengthExpr.Length(0.0)));
		bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance, "HT_B", bspdg2L2DR33L1kC3r33_0.Parameters["HT_B"]);
		bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance, "HT_H", bspdg2L2DR33L1kC3r33_0.Parameters["HT_H"]);
		gyFL2zxl7Yi(bspdg2L2DR33L1kC3r33_0, familyInstance, rC2DBeamSectionModel_0.Profile.Components.Single((RC2DComponent c) => c.Code == "SEC_RECT"));
		FamilyInstance familyInstance2 = bspdg2L2DR33L1kC3r33_0.ocoL20R31hO(func_0("ST_RECT"), new RC2DPointExpr(rC2DLengthExpr2 + rC2DLengthExpr3 * 0.5, rC2DLengthExpr2 + rC2DLengthExpr3 * 0.5));
		bspdg2L2DR33L1kC3r33_0.ML1L2806vuQ(familyInstance2, "HT_Width", "RC2D_Tie_Width", SpecTypeId.Length, "HT_B - 2 * HT_Cover - RC2D_Tie_Dia");
		bspdg2L2DR33L1kC3r33_0.ML1L2806vuQ(familyInstance2, "HT_Height", "RC2D_Tie_Height", SpecTypeId.Length, "HT_H - 2 * HT_Cover - RC2D_Tie_Dia");
		bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance2, "HT_Bar_Dia", bspdg2L2DR33L1kC3r33_0.Parameters["RC2D_Tie_Dia"]);
		bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance2, "HT_Bend_Radius", bspdg2L2DR33L1kC3r33_0.Parameters["RC2D_Tie_Radius"]);
		msvL2t6GnmV(bspdg2L2DR33L1kC3r33_0, familyInstance2, "RC2D_Tie");
		gyFL2zxl7Yi(bspdg2L2DR33L1kC3r33_0, familyInstance2, rC2DBeamSectionModel_0.Tie);
		int num = 0;
		string text = "0 mm";
		string text2 = "0 mm";
		List<string> list = new List<string> { "HT_Cover > 0 mm", "RC2D_Tie_Dia > 1 mm" };
		foreach (RC2DBarRow row in rC2DBeamSectionModel_0.Rows)
		{
			string text3 = "RC2D_Row" + ++num;
			bspdg2L2DR33L1kC3r33_0.Length(text3 + "_Dia", row.Dia);
			FamilyParameter familyParameter_ = bspdg2L2DR33L1kC3r33_0.Integer(text3 + "_Count", row.Count);
			string text4 = "HT_Cover + RC2D_Tie_Dia";
			foreach (RC2DBarRow item in rC2DBeamSectionModel_0.Rows.Where((RC2DBarRow r) => r.Top == row.Top && r.Layer < row.Layer))
			{
				string text5 = "RC2D_Row" + (rC2DBeamSectionModel_0.Rows.IndexOf(item) + 1) + "_Dia";
				text4 = text4 + " + " + text5 + " + if(" + text5 + " > 25 mm, " + text5 + ", 25 mm)";
			}
			string string_ = ((!row.Top) ? ("(" + text4 + ") + " + text3 + "_Dia / 2") : ("HT_H - (" + text4 + ") - " + text3 + "_Dia / 2"));
			if (!row.Top)
			{
				text2 = "(" + text4 + " + " + text3 + "_Dia)";
			}
			else
			{
				text = "(" + text4 + " + " + text3 + "_Dia)";
			}
			string text6 = "HT_Cover + RC2D_Tie_Dia / 2 + if(RC2D_Tie_Radius > (RC2D_Tie_Dia + " + text3 + "_Dia) / 2, RC2D_Tie_Radius, (RC2D_Tie_Dia + " + text3 + "_Dia) / 2)";
			RC2DLengthExpr q27vUlLIgsZLW87u3aZX_ = new RC2DLengthExpr((rC2DBeamSectionModel_0.B - row.Width) / 2.0, text6);
			FamilyInstance familyInstance3 = bspdg2L2DR33L1kC3r33_0.ocoL20R31hO(func_0("BAR_ROW"), new RC2DPointExpr(q27vUlLIgsZLW87u3aZX_, new RC2DLengthExpr(row.Y, string_)));
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance3, "HT_Bar_Dia", bspdg2L2DR33L1kC3r33_0.Parameters[text3 + "_Dia"]);
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance3, "HT_Bar_Count", familyParameter_);
			bspdg2L2DR33L1kC3r33_0.ML1L2806vuQ(familyInstance3, "HT_Width", text3 + "_Width", SpecTypeId.Length, "HT_B - 2 * (" + text6 + ")");
			familyInstance3.LookupParameter("HT_Bar_Role").Set(row.Source.Text("HT_Bar_Role", ""));
			familyInstance3.LookupParameter("HT_Layer_Index").Set(row.Layer);
			gyFL2zxl7Yi(bspdg2L2DR33L1kC3r33_0, familyInstance3, row.Source);
		}
		num = 0;
		foreach (RC2DComponent crossTy in rC2DBeamSectionModel_0.CrossTies)
		{
			string text7 = "RC2D_CrossTie" + ++num;
			double num2 = crossTy.Number("HT_Bar_Dia", rC2DBeamSectionModel_0.TieDia);
			RC2DLengthExpr rC2DLengthExpr4 = bspdg2L2DR33L1kC3r33_0.Length(text7 + "_Offset_X", crossTy.Number("HT_Offset_X", 0.0));
			bspdg2L2DR33L1kC3r33_0.Length(text7 + "_Dia", num2);
			bspdg2L2DR33L1kC3r33_0.Length(text7 + "_Radius", crossTy.Number("HT_Bend_Radius", 3.0 * num2));
			bspdg2L2DR33L1kC3r33_0.Length(text7 + "_StartHook_Length", crossTy.Number("HT_Hook_Start_Length", 10.0 * num2));
			bspdg2L2DR33L1kC3r33_0.Length(text7 + "_EndHook_Length", crossTy.Number("HT_Hook_End_Length", 10.0 * num2));
			bspdg2L2DR33L1kC3r33_0.Number(text7 + "_StartHook_Angle", RC2DParameterValidator.Hook(crossTy, "Start"));
			bspdg2L2DR33L1kC3r33_0.Number(text7 + "_EndHook_Angle", RC2DParameterValidator.Hook(crossTy, "End"));
			FamilyInstance familyInstance4 = bspdg2L2DR33L1kC3r33_0.ocoL20R31hO(func_0("ST_CROSSTIE"), new RC2DPointExpr(rC2DLengthExpr * 0.5 + rC2DLengthExpr4, rC2DLengthExpr2 + rC2DLengthExpr3 * 0.5));
			bspdg2L2DR33L1kC3r33_0.ML1L2806vuQ(familyInstance4, "HT_Length", text7 + "_Length", SpecTypeId.Length, "HT_H - 2 * HT_Cover - RC2D_Tie_Dia");
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance4, "HT_Bar_Dia", bspdg2L2DR33L1kC3r33_0.Parameters[text7 + "_Dia"]);
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance4, "HT_Bend_Radius", bspdg2L2DR33L1kC3r33_0.Parameters[text7 + "_Radius"]);
			msvL2t6GnmV(bspdg2L2DR33L1kC3r33_0, familyInstance4, text7);
			gyFL2zxl7Yi(bspdg2L2DR33L1kC3r33_0, familyInstance4, crossTy);
			string text8 = "if(" + text7 + "_StartHook_Length > " + text7 + "_EndHook_Length, " + text7 + "_StartHook_Length, " + text7 + "_EndHook_Length)";
			list.Add("HT_B - 2 * HT_Cover - RC2D_Tie_Dia > 2 * (abs(" + text7 + "_Offset_X) + 2 * " + text7 + "_Radius + " + text8 + ")");
		}
		list.Add("HT_H > " + text + " + " + text2 + " + 25 mm");
		bspdg2L2DR33L1kC3r33_0.hIiL2ykhxg0(list.Aggregate((string a, string next) => "and(" + a + ", " + next + ")"));
	}

	private static void msvL2t6GnmV(RC2DFamilyBuilder bspdg2L2DR33L1kC3r33_0, FamilyInstance familyInstance_0, string string_0)
	{
		string[] array = new string[2] { "Start", "End" };
		foreach (string text in array)
		{
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance_0, "HT_Hook_" + text + "_Length", bspdg2L2DR33L1kC3r33_0.Parameters[string_0 + "_" + text + "Hook_Length"]);
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance_0, "HT_Hook_" + text + "_Angle_deg", bspdg2L2DR33L1kC3r33_0.Parameters[string_0 + "_" + text + "Hook_Angle"]);
		}
	}

	private static void gyFL2zxl7Yi(RC2DFamilyBuilder bspdg2L2DR33L1kC3r33_0, object object_1, RC2DComponent rC2DComponent_0)
	{
		bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5((FamilyInstance)object_1, "HT_Profile_ID", bspdg2L2DR33L1kC3r33_0.Parameters["HT_Profile_ID"]);
		bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5((FamilyInstance)object_1, "HT_Show_Component", bspdg2L2DR33L1kC3r33_0.Parameters["HT_Show_Component"]);
		((Element)object_1).LookupParameter("HT_Component_ID")?.Set(rC2DComponent_0.Id);
		((Element)object_1).LookupParameter("HT_QTO_Enable").Set(0);
	}

	internal static bool ojk6Hqw5cWJxEfAO0fiV()
	{
		return Me9Icow5NLLs8isRgoxB == null;
	}
}
