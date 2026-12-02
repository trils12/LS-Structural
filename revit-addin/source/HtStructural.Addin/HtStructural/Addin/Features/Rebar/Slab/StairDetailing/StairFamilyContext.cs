using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

internal sealed class StairFamilyContext
{
	[CompilerGenerated]
	private Document atDiAgAmhMk;

	[CompilerGenerated]
	private FamilyInstance sIJiAawQx07;

	[CompilerGenerated]
	private StairLayout mdUiAKL4uuv;

	[CompilerGenerated]
	private StairImportedPlan aSTiAEZCFvw;

	[CompilerGenerated]
	private Transform dKwiA49Im2x;

	internal static object y9h2l9QCyTqTdmvgVV9U;

	public Document Document
	{
		[CompilerGenerated]
		get
		{
			return atDiAgAmhMk;
		}
		[CompilerGenerated]
		set
		{
			atDiAgAmhMk = value;
		}
	}

	public FamilyInstance Instance
	{
		[CompilerGenerated]
		get
		{
			return sIJiAawQx07;
		}
		[CompilerGenerated]
		set
		{
			sIJiAawQx07 = value;
		}
	}

	public StairLayout Layout
	{
		[CompilerGenerated]
		get
		{
			return mdUiAKL4uuv;
		}
		[CompilerGenerated]
		set
		{
			mdUiAKL4uuv = value;
		}
	}

	public StairImportedPlan Plan
	{
		[CompilerGenerated]
		get
		{
			return aSTiAEZCFvw;
		}
		[CompilerGenerated]
		set
		{
			aSTiAEZCFvw = value;
		}
	}

	public Transform ToProject
	{
		[CompilerGenerated]
		get
		{
			return dKwiA49Im2x;
		}
		[CompilerGenerated]
		set
		{
			dKwiA49Im2x = value;
		}
	}

	public bool HasImportedPlan
	{
		get
		{
			if (Plan == null || Plan.Divisions == null)
			{
				return false;
			}
			return Plan.Divisions.Count >= 2;
		}
	}

	internal static bool ks31MKQCSXEet6KVYjvZ()
	{
		return y9h2l9QCyTqTdmvgVV9U == null;
	}
}
