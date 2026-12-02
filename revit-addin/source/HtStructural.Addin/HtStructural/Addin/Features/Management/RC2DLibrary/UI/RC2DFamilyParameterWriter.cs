using System;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

internal static class RC2DFamilyParameterWriter
{
	private static object daVL7Nw5xgg7AO96amAG;

	public static void xlKL2kPf5ey(RC2DFamilyBuilder bspdg2L2DR33L1kC3r33_0, string string_0, RC2DBeamSectionModel rC2DBeamSectionModel_0, Func<string, FamilySymbol> func_0)
	{
		switch (string_0)
		{
		case "SEC_RECT":
		{
			RC2DLengthExpr rC2DLengthExpr_5 = bspdg2L2DR33L1kC3r33_0.Length("HT_B", rC2DBeamSectionModel_0.B);
			RC2DLengthExpr q27vUlLIgsZLW87u3aZX_ = bspdg2L2DR33L1kC3r33_0.Length("HT_H", rC2DBeamSectionModel_0.H);
			bspdg2L2DR33L1kC3r33_0.B8ML2Q3gNQ0(rC2DLengthExpr_5, q27vUlLIgsZLW87u3aZX_);
			break;
		}
		case "BAR_SINGLE":
			bspdg2L2DR33L1kC3r33_0.Integer("HT_Bar_Count", 1);
			bspdg2L2DR33L1kC3r33_0.SiTL2XPp6iA(RC2DGeometryHelper.Circle(bspdg2L2DR33L1kC3r33_0.Length("HT_Bar_Dia", 25.0)));
			bspdg2L2DR33L1kC3r33_0.hIiL2ykhxg0("and(HT_Bar_Dia > 1 mm, HT_Bar_Dia < 81 mm)");
			break;
		case "BAR_ROW":
			CCPL2Fbpgbf(bspdg2L2DR33L1kC3r33_0, func_0("BAR_SINGLE"));
			break;
		case "ST_RECT":
		{
			bspdg2L2DR33L1kC3r33_0.Integer("HT_Leg_Count", 2);
			bspdg2L2DR33L1kC3r33_0.Length("HT_Bar_Spacing", rC2DBeamSectionModel_0.Tie.Number("HT_Bar_Spacing", 100.0));
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_Start_Side", "TOP_RIGHT");
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_End_Side", "TOP_RIGHT");
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_Start_Direction", "IN");
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_End_Direction", "IN");
			RC2DLengthExpr rC2DLengthExpr_5 = bspdg2L2DR33L1kC3r33_0.Length("HT_Width", rC2DBeamSectionModel_0.B - 2.0 * rC2DBeamSectionModel_0.Cover - rC2DBeamSectionModel_0.TieDia);
			RC2DLengthExpr q27vUlLIgsZLW87u3aZX_ = bspdg2L2DR33L1kC3r33_0.Length("HT_Height", rC2DBeamSectionModel_0.H - 2.0 * rC2DBeamSectionModel_0.Cover - rC2DBeamSectionModel_0.TieDia);
			bspdg2L2DR33L1kC3r33_0.Length("HT_Bar_Dia", rC2DBeamSectionModel_0.TieDia);
			RC2DLengthExpr rC2DLengthExpr_2 = bspdg2L2DR33L1kC3r33_0.Length("HT_Bend_Radius", rC2DBeamSectionModel_0.Radius);
			RC2DLengthExpr rC2DLengthExpr_3 = bspdg2L2DR33L1kC3r33_0.Length("HT_Hook_Start_Length", rC2DBeamSectionModel_0.HookLength);
			RC2DLengthExpr rC2DLengthExpr_4 = bspdg2L2DR33L1kC3r33_0.Length("HT_Hook_End_Length", rC2DBeamSectionModel_0.Tie.Number("HT_Hook_End_Length", rC2DBeamSectionModel_0.HookLength));
			bspdg2L2DR33L1kC3r33_0.cpFL2BVJ3hr(rC2DBeamSectionModel_0.Tie);
			bspdg2L2DR33L1kC3r33_0.SiTL2XPp6iA(RC2DGeometryHelper.Stirrup(rC2DLengthExpr_5, q27vUlLIgsZLW87u3aZX_, rC2DLengthExpr_2, rC2DLengthExpr_3, rC2DLengthExpr_4));
			bspdg2L2DR33L1kC3r33_0.hIiL2ykhxg0("and(HT_Width > 2 * HT_Bend_Radius + 1 mm, and(HT_Height > 2 * HT_Bend_Radius + 1 mm, " + nNTL2A5WGvf() + "))");
			break;
		}
		case "ST_CROSSTIE":
		{
			bspdg2L2DR33L1kC3r33_0.Integer("HT_Leg_Count", 1);
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_Start_Side", "BOTTOM_LEFT");
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_End_Side", "TOP_LEFT");
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_Start_Direction", "IN");
			bspdg2L2DR33L1kC3r33_0.SetText("HT_Hook_End_Direction", "IN");
			RC2DLengthExpr q27vUlLIgsZLW87u3aZX_ = bspdg2L2DR33L1kC3r33_0.Length("HT_Length", rC2DBeamSectionModel_0.H - 2.0 * rC2DBeamSectionModel_0.Cover - rC2DBeamSectionModel_0.TieDia);
			bspdg2L2DR33L1kC3r33_0.Length("HT_Bar_Dia", rC2DBeamSectionModel_0.TieDia);
			RC2DLengthExpr rC2DLengthExpr_2 = bspdg2L2DR33L1kC3r33_0.Length("HT_Bend_Radius", rC2DBeamSectionModel_0.Radius);
			RC2DLengthExpr rC2DLengthExpr_3 = bspdg2L2DR33L1kC3r33_0.Length("HT_Hook_Start_Length", rC2DBeamSectionModel_0.HookLength);
			RC2DLengthExpr rC2DLengthExpr_4 = bspdg2L2DR33L1kC3r33_0.Length("HT_Hook_End_Length", rC2DBeamSectionModel_0.HookLength);
			bspdg2L2DR33L1kC3r33_0.cpFL2BVJ3hr((rC2DBeamSectionModel_0.CrossTies.Count <= 0) ? rC2DBeamSectionModel_0.Tie : rC2DBeamSectionModel_0.CrossTies[0]);
			bspdg2L2DR33L1kC3r33_0.SiTL2XPp6iA(RC2DGeometryHelper.oumLyLOm1BO(q27vUlLIgsZLW87u3aZX_, rC2DLengthExpr_2, rC2DLengthExpr_3, rC2DLengthExpr_4));
			bspdg2L2DR33L1kC3r33_0.hIiL2ykhxg0("and(HT_Length > 2 * HT_Bend_Radius + 1 mm, " + nNTL2A5WGvf() + ")");
			break;
		}
		default:
			throw new InvalidOperationException("Chưa có builder: " + string_0);
		}
	}

	private static string nNTL2A5WGvf()
	{
		return "and(HT_Bend_Radius > HT_Bar_Dia / 2, and(HT_Bar_Dia > 1 mm, and(HT_Hook_Start_Length > 1 mm, and(HT_Hook_End_Length > 1 mm, and(RC2D_StartHookValid, RC2D_EndHookValid)))))";
	}

	private static void CCPL2Fbpgbf(RC2DFamilyBuilder bspdg2L2DR33L1kC3r33_0, FamilySymbol familySymbol_0)
	{
		bspdg2L2DR33L1kC3r33_0.Length("HT_Width", 600.0);
		bspdg2L2DR33L1kC3r33_0.Length("HT_Bar_Dia", 25.0);
		bspdg2L2DR33L1kC3r33_0.Integer("HT_Bar_Count", 7);
		bspdg2L2DR33L1kC3r33_0.Formula("RC2D_Valid_Count", SpecTypeId.Boolean.YesNo, "and(HT_Bar_Count > 0, HT_Bar_Count < " + 41 + ")");
		bspdg2L2DR33L1kC3r33_0.Formula("HT_Clear_Spacing", SpecTypeId.Length, "if(HT_Bar_Count > 1, HT_Width / (HT_Bar_Count - 1) - HT_Bar_Dia, HT_Width)");
		bspdg2L2DR33L1kC3r33_0.Formula("RC2D_Row_Divisor", SpecTypeId.Int.Integer, "if(HT_Bar_Count > 1, HT_Bar_Count - 1, 1)");
		for (int i = 0; i < 40; i++)
		{
			string text = "if(HT_Bar_Count > " + i + ", " + i + ", HT_Bar_Count - 1)";
			string string_ = "if(HT_Bar_Count > 1, HT_Width * (" + text + ") / RC2D_Row_Divisor, HT_Width / 2)";
			double double_ = ((i >= 7) ? 600.0 : (600.0 * (double)i / 6.0));
			FamilyInstance familyInstance_ = bspdg2L2DR33L1kC3r33_0.ocoL20R31hO(familySymbol_0, new RC2DPointExpr(new RC2DLengthExpr(double_, string_), RC2DLengthExpr.Length(0.0)));
			bspdg2L2DR33L1kC3r33_0.qy4L2W5yAD5(familyInstance_, "HT_Bar_Dia", bspdg2L2DR33L1kC3r33_0.Parameters["HT_Bar_Dia"]);
			bspdg2L2DR33L1kC3r33_0.ML1L2806vuQ(familyInstance_, "HT_Show_Component", "RC2D_Bar_" + i + "_Visible", SpecTypeId.Boolean.YesNo, "and(HT_Show_Component, and(RC2D_Valid_Count, HT_Bar_Count > " + i + "))");
		}
		bspdg2L2DR33L1kC3r33_0.hIiL2ykhxg0("and(RC2D_Valid_Count, and(HT_Width > 1 mm, or(HT_Bar_Count = 1, HT_Clear_Spacing > if(HT_Bar_Dia > 25 mm, HT_Bar_Dia, 25 mm) - 0.01 mm)))");
	}

	internal static bool uBWfhow5mvWkDp9uhvNm()
	{
		return daVL7Nw5xgg7AO96amAG == null;
	}
}
