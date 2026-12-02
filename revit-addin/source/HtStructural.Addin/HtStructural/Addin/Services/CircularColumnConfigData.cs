using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Services;

public class CircularColumnConfigData : CircularColumnDetailingSettings
{
	internal static object FO4lAiwHEu8MndnUJkbp;

	public DateTime LastSaved { get; set; } = DateTime.Now;

	public string HostMark { get; set; } = "";

	public List<CircularMainRebarConfig> MainRebars { get; set; } = new List<CircularMainRebarConfig>();

	public List<CircularStirrupConfig> Stirrups { get; set; } = new List<CircularStirrupConfig>();

	public List<CircularStructuralStirrupConfig> StructuralStirrups { get; set; } = new List<CircularStructuralStirrupConfig>();

	internal static bool tOuFUfwH4NNnHgglTB8m()
	{
		return FO4lAiwHEu8MndnUJkbp == null;
	}
}
