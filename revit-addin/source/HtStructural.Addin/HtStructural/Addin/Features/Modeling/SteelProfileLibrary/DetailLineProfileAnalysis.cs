using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary;

public class DetailLineProfileAnalysis
{
	[CompilerGenerated]
	private bool pRwlVo3ElJL;

	[CompilerGenerated]
	private string KuilVkYXQeF = string.Empty;

	[CompilerGenerated]
	private ProfileDefinition YfKlVA1fIuM;

	[CompilerGenerated]
	private IList<Curve> iT0lVFqVo6R;

	[CompilerGenerated]
	private string tIKlVYlcgSV = "CUSTOM";

	[CompilerGenerated]
	private bool adUlVdTBrIc;

	private static object lvYsVZQbjSPDWcGHsoqB;

	public bool IsValid
	{
		[CompilerGenerated]
		get
		{
			return pRwlVo3ElJL;
		}
		[CompilerGenerated]
		set
		{
			pRwlVo3ElJL = value;
		}
	}

	public string ErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return KuilVkYXQeF;
		}
		[CompilerGenerated]
		set
		{
			KuilVkYXQeF = value;
		}
	}

	public ProfileDefinition Definition
	{
		[CompilerGenerated]
		get
		{
			return YfKlVA1fIuM;
		}
		[CompilerGenerated]
		set
		{
			YfKlVA1fIuM = value;
		}
	}

	public IList<Curve> CenteredCurves
	{
		[CompilerGenerated]
		get
		{
			return iT0lVFqVo6R;
		}
		[CompilerGenerated]
		set
		{
			iT0lVFqVo6R = value;
		}
	}

	public string DetectedCategory
	{
		[CompilerGenerated]
		get
		{
			return tIKlVYlcgSV;
		}
		[CompilerGenerated]
		set
		{
			tIKlVYlcgSV = value;
		}
	}

	public bool IsTrussCompatible
	{
		[CompilerGenerated]
		get
		{
			return adUlVdTBrIc;
		}
		[CompilerGenerated]
		set
		{
			adUlVdTBrIc = value;
		}
	}

	internal static bool nAEUSvQbNi60NOAfqKqT()
	{
		return lvYsVZQbjSPDWcGHsoqB == null;
	}
}
