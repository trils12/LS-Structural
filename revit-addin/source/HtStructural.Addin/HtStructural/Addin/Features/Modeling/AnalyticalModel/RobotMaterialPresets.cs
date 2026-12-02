using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class RobotMaterialPresets
{
	private static readonly List<RobotMaterialPreset> qlXmufaIGGb;

	internal static object hJOpdf6Gu4puTg128cJU;

	public static IReadOnlyList<RobotMaterialPreset> Presets => qlXmufaIGGb;

	public static List<string> zvimu0g6A1J()
	{
		List<string> list = new List<string>();
		list.Add("(Theo Revit)");
		list.AddRange(qlXmufaIGGb.Select((RobotMaterialPreset p) => p.Name));
		return list;
	}

	public static RobotMaterialPreset Find(string name)
	{
		if (!string.IsNullOrWhiteSpace(name))
		{
			return qlXmufaIGGb.FirstOrDefault((RobotMaterialPreset p) => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
		}
		return null;
	}

	public static string peVmu2cityi(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		string text = string_0.ToUpperInvariant();
		foreach (RobotMaterialPreset item in qlXmufaIGGb.OrderByDescending((RobotMaterialPreset p) => p.Name.Length))
		{
			if (text.Contains(item.Name.ToUpperInvariant()))
			{
				return item.Name;
			}
		}
		if (!text.Contains("M250"))
		{
			if (text.Contains("M300"))
			{
				return "B22.5";
			}
			if (!text.Contains("M350"))
			{
				if (!text.Contains("M400"))
				{
					if (!text.Contains("M450"))
					{
						if (!text.Contains("M500"))
						{
							if (!text.Contains("B22,5"))
							{
								return null;
							}
							return "B22.5";
						}
						return "B40";
					}
					return "B35";
				}
				return "B30";
			}
			return "B25";
		}
		return "B20";
	}

	static RobotMaterialPresets()
	{
		qlXmufaIGGb = new List<RobotMaterialPreset>
		{
			new RobotMaterialPreset
			{
				Name = "B15",
				Type = "Concrete",
				EMpa = 24000.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 8.5,
				Description = "Rb=8.5 MPa, Eb=24000 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "B20",
				Type = "Concrete",
				EMpa = 27500.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 11.5,
				Description = "Rb=11.5 MPa, Eb=27500 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "B22.5",
				Type = "Concrete",
				EMpa = 28500.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 13.0,
				Description = "Mac noi suy giua B20 va B25 (khong co trong bang TCVN)"
			},
			new RobotMaterialPreset
			{
				Name = "B25",
				Type = "Concrete",
				EMpa = 30000.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 14.5,
				Description = "Rb=14.5 MPa, Eb=30000 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "B30",
				Type = "Concrete",
				EMpa = 32500.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 17.0,
				Description = "Rb=17.0 MPa, Eb=32500 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "B35",
				Type = "Concrete",
				EMpa = 34500.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 19.5,
				Description = "Rb=19.5 MPa, Eb=34500 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "B40",
				Type = "Concrete",
				EMpa = 36000.0,
				Poisson = 0.2,
				UnitWeightKnM3 = 25.0,
				StrengthMpa = 22.0,
				Description = "Rb=22.0 MPa, Eb=36000 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "CB240-T",
				Type = "Steel",
				EMpa = 200000.0,
				Poisson = 0.3,
				UnitWeightKnM3 = 78.5,
				StrengthMpa = 210.0,
				Description = "Thep tron tron, Rs=210 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "CB300-T",
				Type = "Steel",
				EMpa = 200000.0,
				Poisson = 0.3,
				UnitWeightKnM3 = 78.5,
				StrengthMpa = 260.0,
				Description = "Rs=260 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "CB300-V",
				Type = "Steel",
				EMpa = 200000.0,
				Poisson = 0.3,
				UnitWeightKnM3 = 78.5,
				StrengthMpa = 260.0,
				Description = "Thep van, Rs=260 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "CB400-V",
				Type = "Steel",
				EMpa = 200000.0,
				Poisson = 0.3,
				UnitWeightKnM3 = 78.5,
				StrengthMpa = 350.0,
				Description = "Thep van, Rs=350 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "CB500-V",
				Type = "Steel",
				EMpa = 200000.0,
				Poisson = 0.3,
				UnitWeightKnM3 = 78.5,
				StrengthMpa = 435.0,
				Description = "Thep van, Rs=435 MPa"
			},
			new RobotMaterialPreset
			{
				Name = "CB600-V",
				Type = "Steel",
				EMpa = 200000.0,
				Poisson = 0.3,
				UnitWeightKnM3 = 78.5,
				StrengthMpa = 520.0,
				Description = "Thep van, Rs=520 MPa"
			}
		};
	}

	internal static bool UW3U106G1yd3F45CQOlY()
	{
		return hJOpdf6Gu4puTg128cJU == null;
	}
}
