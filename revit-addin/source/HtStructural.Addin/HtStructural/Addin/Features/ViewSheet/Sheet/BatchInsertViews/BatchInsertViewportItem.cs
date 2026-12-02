using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.BatchInsertViews;

public class BatchInsertViewportItem
{
	[CompilerGenerated]
	private readonly Viewport SaRnVwflXjk;

	[CompilerGenerated]
	private readonly string E8YnVQYJqRT;

	internal static object cAGHNhhgO87ZZnXALPOe;

	public Viewport Viewport
	{
		[CompilerGenerated]
		get
		{
			return SaRnVwflXjk;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return E8YnVQYJqRT;
		}
	}

	public BatchInsertViewportItem(Viewport viewport_1, string string_1)
	{
		SaRnVwflXjk = viewport_1;
		E8YnVQYJqRT = string_1;
	}

	internal static bool u27JYThgqXR9eX0sulLg()
	{
		return cAGHNhhgO87ZZnXALPOe == null;
	}
}
