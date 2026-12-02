using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal sealed class NamedElementIdOption
{
	[CompilerGenerated]
	private ElementId iCnTnEIaMaq = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string SCmTn4jb789 = string.Empty;

	private static object xS1XM8ricsDq30llvubb;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return iCnTnEIaMaq;
		}
		[CompilerGenerated]
		set
		{
			iCnTnEIaMaq = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return SCmTn4jb789;
		}
		[CompilerGenerated]
		set
		{
			SCmTn4jb789 = value;
		}
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool EQdqqUriTfuWiqvn8FqN()
	{
		return xS1XM8ricsDq30llvubb == null;
	}
}
