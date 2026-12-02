using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Unsorted;

public sealed class FoundationOrFloorTypeItem
{
	[CompilerGenerated]
	private readonly ElementId QwZnTpGOVwp;

	[CompilerGenerated]
	private readonly string fn9nTtXbtKP;

	[CompilerGenerated]
	private readonly string yctnTzlAkYt;

	[CompilerGenerated]
	private readonly bool poRn3VlfifA;

	private static object STo6rwhKtvf8pKTwg3eQ;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return QwZnTpGOVwp;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return fn9nTtXbtKP;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return yctnTzlAkYt;
		}
	}

	public bool IsFloorType
	{
		[CompilerGenerated]
		get
		{
			return poRn3VlfifA;
		}
	}

	public FoundationOrFloorTypeItem(FamilySymbol familySymbol_0)
	{
		if (familySymbol_0 != null)
		{
			QwZnTpGOVwp = familySymbol_0.Id;
			fn9nTtXbtKP = familySymbol_0.Name ?? "Unnamed Foundation Type";
			yctnTzlAkYt = familySymbol_0.FamilyName ?? string.Empty;
			poRn3VlfifA = false;
			return;
		}
		throw new ArgumentNullException("symbol");
	}

	public FoundationOrFloorTypeItem(FloorType floorType_0)
	{
		if (floorType_0 != null)
		{
			QwZnTpGOVwp = floorType_0.Id;
			fn9nTtXbtKP = floorType_0.Name ?? "Unnamed Floor Type";
			yctnTzlAkYt = "Floor";
			poRn3VlfifA = true;
			return;
		}
		throw new ArgumentNullException("floorType");
	}

	public override string ToString()
	{
		return Name;
	}

	internal static bool y1i055hKzcJ6xKllJygp()
	{
		return STo6rwhKtvf8pKTwg3eQ == null;
	}
}
