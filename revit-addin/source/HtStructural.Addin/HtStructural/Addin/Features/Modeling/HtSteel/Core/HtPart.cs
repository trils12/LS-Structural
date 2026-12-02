using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace HtStructural.Addin.Features.Modeling.HtSteel.Core;

public sealed class HtPart
{
	internal static object wkko0cQ8zY5N4cASQpTm;

	public string Id { get; set; } = string.Empty;

	[JsonConverter(typeof(StringEnumConverter))]
	public HtPartKind Kind { get; set; }

	public string Role { get; set; } = string.Empty;

	public string Mark { get; set; } = string.Empty;

	public string AssemblyId { get; set; } = string.Empty;

	public string SourceId { get; set; } = string.Empty;

	public HtPoint3 Start { get; set; } = new HtPoint3();

	public HtPoint3 End { get; set; } = new HtPoint3();

	public HtISection? Section { get; set; }

	[JsonConverter(typeof(StringEnumConverter))]
	public HtSectionAnchor Anchor { get; set; }

	public double RotationDegrees { get; set; }

	public bool MirrorSection { get; set; }

	public double BoltHoleToleranceMm { get; set; }

	public double StartCutDxPerDz { get; set; }

	public double EndCutDxPerDz { get; set; }

	public HtPoint3? LocalU { get; set; }

	public HtPoint3? LocalV { get; set; }

	public List<HtPoint2>? Outline2D { get; set; }

	public List<HtPoint2>? BoltPoints2D { get; set; }

	public List<HtHole3D>? Holes { get; set; }

	[JsonIgnore]
	public double LengthMm => Start.DistanceTo(End);

	[JsonIgnore]
	public double WeightKg
	{
		get
		{
			if (Section != null)
			{
				return (Section.AreaAt(0.0) + 4.0 * Section.AreaAt(0.5) + Section.AreaAt(1.0)) / 6.0 * 1E-06 * LengthMm * 0.001 * Section.DensityKgPerM3;
			}
			return 0.0;
		}
	}

	public string Signature()
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder.Append((int)Kind).Append('|').Append(Role)
			.Append('|')
			.Append(Mark)
			.Append('|')
			.Append(AssemblyId)
			.Append('|')
			.Append(Start)
			.Append('|')
			.Append(End)
			.Append('|')
			.Append((int)Anchor)
			.Append('|')
			.Append(HtSteelFormatHelper.Number(RotationDegrees))
			.Append('|')
			.Append(MirrorSection ? '1' : '0')
			.Append('|')
			.Append(HtSteelFormatHelper.Number(StartCutDxPerDz))
			.Append('|')
			.Append(HtSteelFormatHelper.Number(EndCutDxPerDz))
			.Append('|');
		HtISection? section = Section;
		object obj;
		if (section != null)
		{
			obj = section.Signature();
			if (obj != null)
			{
				goto IL_00fd;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_00fd;
		IL_00fd:
		stringBuilder2.Append((string?)obj);
		if (Holes != null && Holes.Count > 0)
		{
			stringBuilder.Append("|H:").Append(Holes.Count);
			foreach (HtHole3D hole in Holes)
			{
				stringBuilder.Append(';').Append(hole.Center).Append(':')
					.Append(HtSteelFormatHelper.Number(hole.DiameterMm));
			}
		}
		return HtSteelFormatHelper.PjsMG1T9Ouw(stringBuilder.ToString());
	}

	internal static bool G8kkC1Q5VuFq9IyqCkbA()
	{
		return wkko0cQ8zY5N4cASQpTm == null;
	}
}
