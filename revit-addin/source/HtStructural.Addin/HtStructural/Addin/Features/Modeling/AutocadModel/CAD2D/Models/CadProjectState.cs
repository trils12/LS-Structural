using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.Models;

public sealed class CadProjectState
{
	internal static object TThHS2rHGNyu7MBWfcn7;

	public int Version { get; set; } = 1;

	public string ProjectId { get; set; } = Guid.NewGuid().ToString("N");

	public List<CadSource> Sources { get; set; } = new List<CadSource>();

	public List<CadViewMapping> Mappings { get; set; } = new List<CadViewMapping>();

	public CadSettings Settings { get; set; } = new CadSettings();

	internal static bool wZl7DjrHhnhFo7sWlFjZ()
	{
		return TThHS2rHGNyu7MBWfcn7 == null;
	}
}
