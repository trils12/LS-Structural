using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.ColumnViewArranger;

public class ColumnViewArrangerTitleBlockOption
{
	[CompilerGenerated]
	private FamilySymbol tqdUtNtTbbK;

	[CompilerGenerated]
	private string VwbUtcKpHI2;

	private static object tXUTh4wrDUQXk56ErQEK;

	public FamilySymbol Symbol
	{
		[CompilerGenerated]
		get
		{
			return tqdUtNtTbbK;
		}
		[CompilerGenerated]
		set
		{
			tqdUtNtTbbK = value;
		}
	}

	public ElementId Id
	{
		get
		{
			FamilySymbol symbol = Symbol;
			object obj;
			if (symbol == null)
			{
				obj = null;
			}
			else
			{
				obj = symbol.Id;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_001b;
			IL_001b:
			return (ElementId)obj;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return VwbUtcKpHI2;
		}
		[CompilerGenerated]
		set
		{
			VwbUtcKpHI2 = value;
		}
	}

	public ColumnViewArrangerTitleBlockOption(FamilySymbol familySymbol_1)
	{
		Symbol = familySymbol_1;
		object obj;
		if (familySymbol_1 != null)
		{
			obj = familySymbol_1.FamilyName;
			if (obj != null)
			{
				goto IL_001f;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_001f;
		IL_002a:
		object obj2;
		string text = (string)obj2;
		string text2;
		DisplayName = ((string.IsNullOrWhiteSpace(text2) || text2.Equals(text, StringComparison.OrdinalIgnoreCase)) ? text : (text2 + " : " + text));
		return;
		IL_001f:
		text2 = (string)obj;
		if (familySymbol_1 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = familySymbol_1.Name;
			if (obj2 != null)
			{
				goto IL_002a;
			}
		}
		obj2 = "";
		goto IL_002a;
	}

	internal static bool L9IvdBwrbsCWmQdJUkoT()
	{
		return tXUTh4wrDUQXk56ErQEK == null;
	}
}
