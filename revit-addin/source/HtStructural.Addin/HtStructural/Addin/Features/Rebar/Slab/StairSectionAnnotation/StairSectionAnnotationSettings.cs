using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Autodesk.Revit.DB;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Rebar.Slab.StairSectionAnnotation;

internal sealed class StairSectionAnnotationSettings
{
	internal static object iaRQhBQCsomh8VNaRoyA;

	public string DimensionTypeName { get; set; } = string.Empty;

	public string SpotElevationTypeName { get; set; } = string.Empty;

	public string RebarTagTypeName { get; set; } = string.Empty;

	public string TextNoteTypeName { get; set; } = string.Empty;

	[JsonIgnore]
	public ElementId DimensionTypeId { get; set; } = ElementId.InvalidElementId;

	[JsonIgnore]
	public ElementId SpotElevationTypeId { get; set; } = ElementId.InvalidElementId;

	[JsonIgnore]
	public ElementId RebarTagTypeId { get; set; } = ElementId.InvalidElementId;

	[JsonIgnore]
	public ElementId TextNoteTypeId { get; set; } = ElementId.InvalidElementId;

	public double DimensionOffsetPaperMm { get; set; } = 10.0;

	public double TagOffsetPaperMm { get; set; } = 8.0;

	public double TreadMm { get; set; } = 280.0;

	public double RiserMm { get; set; } = 171.4;

	public double LandingDepthMm { get; set; } = 1150.0;

	public bool AddOverallDimensions { get; set; } = true;

	public bool AddStepDimensions { get; set; }

	public bool AddSpotElevations { get; set; } = true;

	public bool AddRebarTags { get; set; } = true;

	public bool AddConstructionNote { get; set; }

	public bool ReplaceExistingAnnotations { get; set; } = true;

	[JsonIgnore]
	public Dictionary<string, StairTagOverride> TagOverrides { get; set; } = new Dictionary<string, StairTagOverride>(StringComparer.OrdinalIgnoreCase);

	private static string GetConfigPath()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "Configs");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "StairSectionAnnotationSettings.json");
	}

	public static StairSectionAnnotationSettings Load()
	{
		try
		{
			string configPath = GetConfigPath();
			if (File.Exists(configPath))
			{
				return JsonConvert.DeserializeObject<StairSectionAnnotationSettings>(File.ReadAllText(configPath, Encoding.UTF8)) ?? new StairSectionAnnotationSettings();
			}
		}
		catch
		{
		}
		return new StairSectionAnnotationSettings();
	}

	public void Save()
	{
		try
		{
			string configPath = GetConfigPath();
			string contents = JsonConvert.SerializeObject(this, Formatting.Indented);
			File.WriteAllText(configPath, contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	internal static bool ovyM9SQCHSts2vw5KPHV()
	{
		return iaRQhBQCsomh8VNaRoyA == null;
	}
}
