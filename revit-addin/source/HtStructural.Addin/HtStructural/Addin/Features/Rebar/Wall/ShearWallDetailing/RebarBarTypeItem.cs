using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;

public class RebarBarTypeItem
{
	[CompilerGenerated]
	private ElementId L8fnginl5fi;

	[CompilerGenerated]
	private string SYpngej3YQC;

	[CompilerGenerated]
	private double o81nglNejGp;

	[CompilerGenerated]
	private RebarBarType P90ngMFGSZA;

	private static object GryLTmhp3EQchgm1MgdL;

	[Bindable(false)]
	internal ElementId Id
	{
		[CompilerGenerated]
		get
		{
			return L8fnginl5fi;
		}
		[CompilerGenerated]
		set
		{
			L8fnginl5fi = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return SYpngej3YQC;
		}
		[CompilerGenerated]
		set
		{
			SYpngej3YQC = value;
		}
	}

	public double BarModelDiameter
	{
		[CompilerGenerated]
		get
		{
			return o81nglNejGp;
		}
		[CompilerGenerated]
		set
		{
			o81nglNejGp = value;
		}
	}

	[Bindable(false)]
	internal RebarBarType RawType
	{
		[CompilerGenerated]
		get
		{
			return P90ngMFGSZA;
		}
		[CompilerGenerated]
		set
		{
			P90ngMFGSZA = value;
		}
	}

	internal static bool guZ0UWhpZuoZkU4tjfCc()
	{
		return GryLTmhp3EQchgm1MgdL == null;
	}
}
