using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public sealed class FamilySymbolItem
{
	[CompilerGenerated]
	private readonly FamilySymbol Bd7nT4nVm32;

	[CompilerGenerated]
	private readonly string Wf2nToPYqtU;

	internal static object ueax7shKkrid9QEvGp8y;

	public FamilySymbol Symbol
	{
		[CompilerGenerated]
		get
		{
			return Bd7nT4nVm32;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return Wf2nToPYqtU;
		}
	}

	public FamilySymbolItem(FamilySymbol familySymbol_1)
	{
		Bd7nT4nVm32 = familySymbol_1 ?? throw new ArgumentNullException("symbol");
		Wf2nToPYqtU = familySymbol_1.FamilyName + " : " + familySymbol_1.Name;
	}

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool B5ChhwhKAV7XHI7HtUnB()
	{
		return ueax7shKkrid9QEvGp8y == null;
	}
}
