using System;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

internal static class ProfileFamilyRuleCatalog
{
	internal static object p1Cc1XQbeymPau1gIPn4;

	public static ProfileFamilyRule fMBlV11HEPu(ProfileDefinition profileDefinition_0, bool bool_0)
	{
		if (profileDefinition_0 != null)
		{
			string text = (profileDefinition_0.Category ?? string.Empty).ToUpperInvariant();
			switch (text)
			{
			case "BOX_RECT":
				if (!(Math.Abs(profileDefinition_0.Width - profileDefinition_0.Height) >= 1.0))
				{
					return nZplV7cbBXd("square hollow|shs|hss square|hollow structural section|hss|box|hop|hộp", "round|pipe|circular|angle|channel|flange|tee|rectangular|rhs", "SHS-Square Hollow Section.rfa|M_HSS-Hollow Structural Section.rfa", "SHS-Square Hollow Section-Column.rfa|M_HSS-Hollow Structural Section-Column.rfa", bool_0);
				}
				return nZplV7cbBXd("rectangular hollow|rhs|hss rectangular|hollow structural section|hss|box|hop|hộp", "square|shs|round|pipe|circular|angle|channel|flange|tee", "RHS-Rectangular Hollow Section.rfa|M_HSS-Hollow Structural Section.rfa", "RHS-Rectangular Hollow Section-Column.rfa|M_HSS-Hollow Structural Section-Column.rfa", bool_0);
			case "I_BEAM":
				return nZplV7cbBXd("universal beam|wide flange|w-wide|w shapes|i beam|i-beam|ipe|rsj", "hollow|hss|pipe|round|angle|channel|tee", "UB-Universal Beam.rfa|M_W-Wide Flange.rfa|UC-Universal Column.rfa", "UB-Universal Beam-Column.rfa|M_W-Wide Flange-Column.rfa", bool_0);
			case "L_ANGLE":
				return nZplV7cbBXd("l-angle|l angle|equal angles|unequal angles|steel angle|rsa|angle|thep goc|thép góc", "double|hollow|hss|pipe|round|channel|flange|tee", "M_L-Angle.rfa|RSA-Rectangular Steel Angle.rfa", "M_L-Anglel-Column.rfa", bool_0);
			case "C_CHANNEL":
				return nZplV7cbBXd("c-channel|parallel flange channel|pfc|miscellaneous channel|c shapes|channel|thep u|thép u|thep c|thép c", "double|hollow|hss|pipe|round|angle|tee", "M_C-Channel.rfa|PFC-Parallel Flange Channel.rfa", "M_C-Channel-Column.rfa|PFC-Parallel Flange Channel-Column.rfa", bool_0);
			case "H_BEAM":
				return nZplV7cbBXd("universal column|wide flange|w-wide|w shapes|uc|h beam|h-beam", "hollow|hss|pipe|round|angle|channel|tee", "UC-Universal Column.rfa|M_W-Wide Flange.rfa|UB-Universal Beam.rfa", "UC-Universal Column-Column.rfa|M_W-Wide Flange-Column.rfa", bool_0);
			default:
				throw new InvalidOperationException("Chưa có catalog Family cho loại tiết diện " + text + ".");
			case "PIPE_ROUND":
				return nZplV7cbBXd("circular hollow|chs|round structural tubing|hss round|pipe|round|ong|ống", "square|shs|rectangular|rhs|angle|channel|flange|tee|bars", "M_HSS-Round Structural Tubing.rfa|M_Pipe.rfa", "CHS-Circular Hollow Section-Column.rfa|M_Pipe-Column.rfa", bool_0);
			}
		}
		throw new ArgumentNullException("profile");
	}

	private static ProfileFamilyRule nZplV7cbBXd(string string_0, string string_1, object object_1, string string_2, bool bool_0)
	{
		return new ProfileFamilyRule
		{
			Keywords = Split(string_0),
			Banned = Split("concrete|precast|btct|timber|wood|joist|pile|detail item|as_ext_|" + string_1),
			Files = Split((string)(bool_0 ? string_2 : object_1))
		};
	}

	private static string[] Split(string value)
	{
		return value.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray();
	}

	internal static bool YvschUQblF7UkeCOmh5w()
	{
		return p1Cc1XQbeymPau1gIPn4 == null;
	}
}
