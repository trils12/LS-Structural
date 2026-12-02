using System;

namespace HtStructural.Addin.Models;

public class ElementNumberingSettings
{
	internal static object? hfO5Mnh4qagLZok7ttBn;

	public string? SelectedCategory { get; set; }

	public string? SelectedParameter { get; set; }

	public string Prefix { get; set; } = string.Empty;

	public string Suffix { get; set; } = string.Empty;

	public int Step { get; set; } = 1;

	public int StartValue { get; set; } = 1;

	public bool FromPhaseUp { get; set; }

	public bool FromPhaseDown { get; set; }

	public bool FromRightUp { get; set; }

	public bool FromRightDown { get; set; }

	public bool BeamDirectionX { get; set; } = true;

	public bool BeamDirectionY { get; set; }

	public bool BeamDirectionOther { get; set; }

	public bool UseNestedFamily { get; set; }

	public string? SelectedNestedFamily { get; set; }

	public bool GroupIdentical { get; set; }

	public double Tolerance { get; set; } = 1.0;

	public bool CompareBaseLength { get; set; } = true;

	public bool CompareCutLength { get; set; }

	public bool CompareVolume { get; set; }

	public DateTime LastUpdated { get; set; } = DateTime.Now;

	internal static bool akpRYOh4gS794uqmSY9k()
	{
		return hfO5Mnh4qagLZok7ttBn == null;
	}
}
