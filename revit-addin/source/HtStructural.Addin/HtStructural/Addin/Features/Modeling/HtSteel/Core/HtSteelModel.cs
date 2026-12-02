using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtSteelModel
{
	private static readonly JsonSerializerSettings Settings;

	private static object NRp924Q5rygPOvGKrw8s;

	public int SchemaVersion { get; set; } = 1;

	public string ProjectId { get; set; } = string.Empty;

	public string Name { get; set; } = string.Empty;

	public DateTime ModifiedUtc { get; set; } = DateTime.UtcNow;

	public List<HtPart> Parts { get; set; } = new List<HtPart>();

	public List<HtAssembly> Assemblies { get; set; } = new List<HtAssembly>();

	public List<HtGeneratorRecord> Generators { get; set; } = new List<HtGeneratorRecord>();

	public List<HtGridLine> Grids { get; set; } = new List<HtGridLine>();

	public List<HtLevel> Levels { get; set; } = new List<HtLevel>();

	public List<HtConstructionLine> ConstructionLines { get; set; } = new List<HtConstructionLine>();

	public List<HtConnectionComponent> Components { get; set; } = new List<HtConnectionComponent>();

	public List<HtRoofSystem> RoofSystems { get; set; } = new List<HtRoofSystem>();

	public List<string> DetachedPartIds { get; set; } = new List<string>();

	public HtPart? FindPart(string? id)
	{
		if (string.IsNullOrEmpty(id))
		{
			return null;
		}
		return Parts.FirstOrDefault((HtPart p) => string.Equals(p.Id, id, StringComparison.Ordinal));
	}

	public HtSteelModel DeepClone()
	{
		return FromJson(ToJson());
	}

	public string ToJson()
	{
		return JsonConvert.SerializeObject(this, Settings);
	}

	public static HtSteelModel FromJson(string json)
	{
		if (!string.IsNullOrWhiteSpace(json))
		{
			HtSteelModel htSteelModel = JsonConvert.DeserializeObject<HtSteelModel>(json, Settings);
			if (htSteelModel == null)
			{
				throw new InvalidOperationException("Khong doc duoc mo hinh HT Steel.");
			}
			if (htSteelModel.SchemaVersion > 1)
			{
				throw new InvalidOperationException("Mo hinh HT Steel duoc luu boi phien ban moi hon (schema " + htSteelModel.SchemaVersion + ").");
			}
			return htSteelModel;
		}
		throw new ArgumentException("JSON mo hinh rong.", "json");
	}

	public IReadOnlyList<string> Validate()
	{
		List<string> list = new List<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (HtPart part in Parts)
		{
			if (!string.IsNullOrWhiteSpace(part.Id))
			{
				if (!hashSet.Add(part.Id))
				{
					list.Add("Trung Id part: " + part.Id);
				}
			}
			else
			{
				list.Add("Part khong co Id (mark " + part.Mark + ").");
			}
			if (!(part.LengthMm >= 1.0))
			{
				list.Add("Part qua ngan: " + part.Id);
			}
			if ((part.Kind == HtPartKind.Beam || part.Kind == HtPartKind.Column) && part.Section == null)
			{
				list.Add("Part thieu tiet dien: " + part.Id);
			}
		}
		foreach (HtAssembly assembly in Assemblies)
		{
			foreach (string partId in assembly.PartIds)
			{
				if (!hashSet.Contains(partId))
				{
					list.Add("Assembly " + assembly.Id + " tham chieu part khong ton tai: " + partId);
				}
			}
		}
		return list;
	}

	public string ContentSignature()
	{
		return HtSteelFormatHelper.PjsMG1T9Ouw(string.Join(";", from p in Parts.OrderBy((HtPart p) => p.Id, StringComparer.Ordinal)
			select p.Id + "=" + p.Signature()));
	}

	static HtSteelModel()
	{
		Settings = new JsonSerializerSettings
		{
			Culture = CultureInfo.InvariantCulture,
			Formatting = Formatting.None,
			NullValueHandling = NullValueHandling.Ignore,
			FloatFormatHandling = FloatFormatHandling.DefaultValue
		};
	}

	internal static bool ykTKjSQ5XSFgAICSSQSH()
	{
		return NRp924Q5rygPOvGKrw8s == null;
	}
}
