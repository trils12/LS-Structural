using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

public sealed class ViewDuplicateOptionItem
{
	[CompilerGenerated]
	private readonly string EVAgirECyx;

	[CompilerGenerated]
	private readonly ViewDuplicateOption? cT5geGPkfQ;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return EVAgirECyx;
		}
	}

	public ViewDuplicateOption? Value
	{
		[CompilerGenerated]
		get
		{
			return cT5geGPkfQ;
		}
	}

	public ViewDuplicateOptionItem(string string_1, ViewDuplicateOption? nullable_1)
	{
		EVAgirECyx = string_1;
		cT5geGPkfQ = nullable_1;
	}
}
