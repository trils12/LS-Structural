using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.TitleBlockSync;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class TitleBlockSheetItem
{
	[CompilerGenerated]
	private ElementId fhFLLOtQ0cK;

	[CompilerGenerated]
	private string jE5LLqe4R07;

	[CompilerGenerated]
	private string HlqLLgLgvKZ;

	[CompilerGenerated]
	private string P8pLLaOhMt9;

	[CompilerGenerated]
	private string xYMLLKKmAyp;

	[CompilerGenerated]
	private double FTsLLEjhbng;

	[CompilerGenerated]
	private double WVaLL4fkFGD;

	internal static object ptRepOwXgxja1nn8XFbr;

	public ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return fhFLLOtQ0cK;
		}
		[CompilerGenerated]
		set
		{
			fhFLLOtQ0cK = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return jE5LLqe4R07;
		}
		[CompilerGenerated]
		set
		{
			jE5LLqe4R07 = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return HlqLLgLgvKZ;
		}
		[CompilerGenerated]
		set
		{
			HlqLLgLgvKZ = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return P8pLLaOhMt9;
		}
		[CompilerGenerated]
		set
		{
			P8pLLaOhMt9 = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return xYMLLKKmAyp;
		}
		[CompilerGenerated]
		set
		{
			xYMLLKKmAyp = value;
		}
	}

	public double LocationX
	{
		[CompilerGenerated]
		get
		{
			return FTsLLEjhbng;
		}
		[CompilerGenerated]
		set
		{
			FTsLLEjhbng = value;
		}
	}

	public double LocationY
	{
		[CompilerGenerated]
		get
		{
			return WVaLL4fkFGD;
		}
		[CompilerGenerated]
		set
		{
			WVaLL4fkFGD = value;
		}
	}

	public string DisplayName => FamilyName + " - " + TypeName;

	public TitleBlockSheetItem(FamilyInstance familyInstance_0)
	{
		Id = familyInstance_0.Id;
		FamilySymbol symbol = familyInstance_0.Symbol;
		FamilyName = symbol.FamilyName;
		TypeName = symbol.Name;
		ViewSheet viewSheet = familyInstance_0.Document.GetElement(familyInstance_0.OwnerViewId) as ViewSheet;
		if (viewSheet != null)
		{
			SheetNumber = viewSheet.SheetNumber;
			SheetName = viewSheet.Name;
		}
		XYZ xYZ = TitleBlockSyncService.oWeLLpYac0M(familyInstance_0, viewSheet);
		if (xYZ != null)
		{
			LocationX = Math.Round(UnitUtils.ConvertFromInternalUnits(xYZ.X, UnitTypeId.Millimeters), 2);
			LocationY = Math.Round(UnitUtils.ConvertFromInternalUnits(xYZ.Y, UnitTypeId.Millimeters), 2);
		}
	}

	internal static bool fsQ52UwXa8pNx9fL46iS()
	{
		return ptRepOwXgxja1nn8XFbr == null;
	}
}
