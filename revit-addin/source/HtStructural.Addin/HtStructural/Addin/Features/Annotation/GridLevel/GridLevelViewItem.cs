using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.GridLevel;

public class GridLevelViewItem
{
	[CompilerGenerated]
	private bool jLKU2gcFjtX;

	[CompilerGenerated]
	private View xKBU2aFaLFd;

	private static object rODPV8wGfVwhmi1tVxNu;

	public bool IsSelected
	{
		[CompilerGenerated]
		get
		{
			return jLKU2gcFjtX;
		}
		[CompilerGenerated]
		set
		{
			jLKU2gcFjtX = value;
		}
	}

	public View TargetView
	{
		[CompilerGenerated]
		get
		{
			return xKBU2aFaLFd;
		}
		[CompilerGenerated]
		set
		{
			xKBU2aFaLFd = value;
		}
	}

	public string ViewName => TargetView?.Name;

	public string ViewTypeName => TargetView?.ViewType.ToString();

	internal static bool mmiP6bwGIwtI6ZnvfvHi()
	{
		return rODPV8wGfVwhmi1tVxNu == null;
	}
}
