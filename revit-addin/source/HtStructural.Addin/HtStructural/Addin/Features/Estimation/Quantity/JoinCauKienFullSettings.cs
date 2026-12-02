using System.Collections.Generic;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class JoinCauKienFullSettings
{
	private static object o61DMWwG3lZqxLhFk0X1;

	public string LastTemplateName { get; set; } = "Mặc định";

	public string Scope { get; set; } = "active_view";

	public string SelectedLevelName { get; set; } = "";

	public bool IncludeCol { get; set; } = true;

	public bool IncludeBeam { get; set; } = true;

	public bool IncludeWall { get; set; } = true;

	public bool IncludeFloor { get; set; } = true;

	public bool IncludeFound { get; set; } = true;

	public bool IncludeArchWall { get; set; } = true;

	public bool IncludeGeneric { get; set; } = true;

	public bool IncludeTouchContact { get; set; }

	public string MarkFilter { get; set; } = "";

	public Dictionary<string, JoinTemplateItem> Templates { get; set; } = new Dictionary<string, JoinTemplateItem>();

	internal static bool rR8EGmwGZOK0lFkpSuu6()
	{
		return o61DMWwG3lZqxLhFk0X1 == null;
	}
}
