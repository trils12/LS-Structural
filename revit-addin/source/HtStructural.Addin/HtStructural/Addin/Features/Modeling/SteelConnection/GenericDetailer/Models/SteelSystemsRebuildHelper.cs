using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using HtStructural.Addin.Features.Modeling.HtSteel.Core;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

internal static class SteelSystemsRebuildHelper
{
	private static readonly string[] RwuM2emuv3g;

	private static object qGge4eQug3JBKSYIsj8t;

	private static string R(double v)
	{
		return Math.Round(v).ToString(CultureInfo.InvariantCulture);
	}

	public static string TItM2CefgJV(HtSteelModel htSteelModel_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (HtPart item in htSteelModel_0.Parts.Where((HtPart p) => Enumerable.Contains(RwuM2emuv3g, p.Role) && !p.SourceId.StartsWith("SYS:ROOF:", StringComparison.Ordinal) && p.Id.IndexOf("LEANTO:", StringComparison.Ordinal) < 0).OrderBy((HtPart p) => p.Id, StringComparer.Ordinal))
		{
			stringBuilder.Append(item.Id).Append('|').Append(R(item.Start.X))
				.Append(',')
				.Append(R(item.Start.Y))
				.Append(',')
				.Append(R(item.Start.Z))
				.Append('|')
				.Append(R(item.End.X))
				.Append(',')
				.Append(R(item.End.Y))
				.Append(',')
				.Append(R(item.End.Z))
				.Append('|')
				.Append(R(item.RotationDegrees))
				.Append((!item.MirrorSection) ? "" : "m")
				.Append((int)item.Anchor);
			if (item.Section != null)
			{
				stringBuilder.Append('|').Append(R(item.Section.DepthStart)).Append(',')
					.Append(R(item.Section.DepthEnd))
					.Append(',')
					.Append(R(item.Section.TopFlangeWidthStart));
			}
			stringBuilder.Append(';');
		}
		foreach (HtGridLine item2 in htSteelModel_0.Grids.OrderBy((HtGridLine g) => g.Name, StringComparer.Ordinal))
		{
			stringBuilder.Append(item2.Name).Append('@').Append(R(item2.Start.X))
				.Append(',')
				.Append(R(item2.Start.Y))
				.Append(';');
		}
		return stringBuilder.ToString();
	}

	private static int Order(string kind)
	{
		return kind switch
		{
			"Monitor" => 0, 
			"RoofPurlin" => 1, 
			"Bracing" => 5, 
			"WallGirt" => 2, 
			"LeanTo" => 3, 
			"Canopy" => 4, 
			_ => 9, 
		};
	}

	public static string kPmM2ipRp1Z(HtSteelModel htSteelModel_0)
	{
		if (htSteelModel_0.RoofSystems.Count == 0)
		{
			return string.Empty;
		}
		int num = 0;
		List<string> list = new List<string>();
		foreach (HtRoofSystem item in htSteelModel_0.RoofSystems.OrderBy((HtRoofSystem s) => Order(s.Kind)).ToList())
		{
			if (!htSteelModel_0.RoofSystems.Contains(item))
			{
				continue;
			}
			try
			{
				int num2;
				string lastReport;
				switch (item.Kind)
				{
				default:
					continue;
				case "Monitor":
				case "RoofPurlin":
					num2 = RoofPurlinGenerator.fuiMrJmeWyc(htSteelModel_0, item, bool_0: false);
					lastReport = RoofPurlinGenerator.LastReport;
					break;
				case "LeanTo":
				case "Canopy":
					num2 = LeanToCanopyGenerator.qSkM0v3GvM4(htSteelModel_0, item, bool_0: false);
					lastReport = LeanToCanopyGenerator.LastReport;
					break;
				case "Bracing":
					num2 = BracingSystemGenerator.nuSM2nwxFkv(htSteelModel_0, item, bool_0: false);
					lastReport = BracingSystemGenerator.LastReport;
					break;
				case "WallGirt":
					num2 = WallGirtGenerator.loiMXfxSNqK(htSteelModel_0, item, bool_0: false);
					lastReport = WallGirtGenerator.LastReport;
					break;
				}
				if (num2 <= 0)
				{
					list.Add(item.Kind + ": " + lastReport);
				}
				else
				{
					num++;
				}
			}
			catch (Exception ex)
			{
				list.Add(item.Kind + ": " + ex.Message);
			}
		}
		htSteelModel_0.ModifiedUtc = DateTime.UtcNow;
		string text = "Đã tự cập nhật " + num.ToString(CultureInfo.InvariantCulture) + " hệ phụ theo khung mới";
		if (list.Count <= 0)
		{
			return text;
		}
		return text + " · ⚠ " + string.Join(" | ", list);
	}

	static SteelSystemsRebuildHelper()
	{
		RwuM2emuv3g = new string[3] { "Column", "Rafter", "GableColumn" };
	}

	internal static bool vlK6oXQuaTpJJeVgXA4t()
	{
		return qGge4eQug3JBKSYIsj8t == null;
	}
}
