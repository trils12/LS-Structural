using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

public class ConnectionModel
{
	private static object JW5d3prxHN8EMUWFry13;

	public string Name { get; set; } = "LK-01";

	public int SchemaVersion { get; set; } = 1;

	public List<MemberPart> Members { get; set; } = new List<MemberPart>();

	public List<PlatePart> Plates { get; set; } = new List<PlatePart>();

	public List<BoltGroup> Bolts { get; set; } = new List<BoltGroup>();

	public List<WeldPart> Welds { get; set; } = new List<WeldPart>();

	public List<DrawingViewDef> Views { get; set; } = new List<DrawingViewDef>();

	public DrawingSheetSettings Sheet { get; set; } = new DrawingSheetSettings();

	public bool HasRevitOrigin { get; set; }

	public double OriginXMm { get; set; }

	public double OriginYMm { get; set; }

	public double OriginZMm { get; set; }

	[JsonIgnore]
	public IEnumerable<PartBase> AllParts => Members.Cast<PartBase>().Concat(Plates).Concat(Bolts)
		.Concat(Welds);

	public void Add(PartBase part)
	{
		if (part is MemberPart item)
		{
			Members.Add(item);
		}
		else if (part is PlatePart item2)
		{
			Plates.Add(item2);
		}
		else if (!(part is BoltGroup item3))
		{
			if (part is WeldPart item4)
			{
				Welds.Add(item4);
			}
		}
		else
		{
			Bolts.Add(item3);
		}
	}

	public bool Remove(PartBase part)
	{
		if (!(part is MemberPart item))
		{
			if (!(part is PlatePart item2))
			{
				if (!(part is BoltGroup item3))
				{
					if (part is WeldPart item4)
					{
						return Welds.Remove(item4);
					}
					return false;
				}
				return Bolts.Remove(item3);
			}
			return Plates.Remove(item2);
		}
		return Members.Remove(item);
	}

	public string NextName(string prefix)
	{
		int num = 0;
		foreach (PartBase allPart in AllParts)
		{
			if (allPart.Name != null && allPart.Name.StartsWith(prefix, StringComparison.Ordinal) && int.TryParse(allPart.Name.Substring(prefix.Length), out var result) && result > num)
			{
				num = result;
			}
		}
		return prefix + (num + 1);
	}

	internal static bool QBtIxxrxU6F1F0VcMI0o()
	{
		return JW5d3prxHN8EMUWFry13 == null;
	}
}
