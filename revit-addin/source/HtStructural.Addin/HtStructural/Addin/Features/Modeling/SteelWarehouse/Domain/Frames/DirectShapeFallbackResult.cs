using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class DirectShapeFallbackResult
{
	[CompilerGenerated]
	private readonly DirectShape nUyMf45GIY7;

	[CompilerGenerated]
	private readonly string dAIMfoTbHsL;

	internal static object AjmCAcQ1mHpbxbEhH9JK;

	public DirectShape Element
	{
		[CompilerGenerated]
		get
		{
			return nUyMf45GIY7;
		}
	}

	public string Warning
	{
		[CompilerGenerated]
		get
		{
			return dAIMfoTbHsL;
		}
	}

	public DirectShapeFallbackResult(DirectShape directShape_1, string string_1)
	{
		nUyMf45GIY7 = directShape_1;
		dAIMfoTbHsL = string_1;
	}

	internal static bool b9RQQdQ1jW32PtLmPOal()
	{
		return AjmCAcQ1mHpbxbEhH9JK == null;
	}
}
