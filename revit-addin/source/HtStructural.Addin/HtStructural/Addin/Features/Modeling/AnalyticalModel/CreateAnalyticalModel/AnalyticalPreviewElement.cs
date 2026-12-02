using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreateAnalyticalModel;

public abstract class AnalyticalPreviewElement
{
	[CompilerGenerated]
	private string kLBjsW7wjs9;

	[CompilerGenerated]
	private ElementId N0Wjs8jEUrV;

	[CompilerGenerated]
	private BuiltInCategory mLqjs5010Xj;

	[CompilerGenerated]
	private string BhejsuBWSN9;

	[CompilerGenerated]
	private string mMOjs1mc2pk;

	[CompilerGenerated]
	private ElementId f90js7ijsD6;

	[CompilerGenerated]
	private string l75jsODfEWy;

	[CompilerGenerated]
	private ElementId SpmjsqYQnsm;

	[CompilerGenerated]
	private bool Y3Ejsg56Dua;

	[CompilerGenerated]
	private string Jw0jsaYFDRc;

	[CompilerGenerated]
	private double LUujsKwOyAp;

	private static object OJ0LNi6r5Z2xaeXR0qjj;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return kLBjsW7wjs9;
		}
		[CompilerGenerated]
		set
		{
			kLBjsW7wjs9 = value;
		}
	}

	public ElementId PhysicalId
	{
		[CompilerGenerated]
		get
		{
			return N0Wjs8jEUrV;
		}
		[CompilerGenerated]
		set
		{
			N0Wjs8jEUrV = value;
		}
	}

	public BuiltInCategory Category
	{
		[CompilerGenerated]
		get
		{
			return mLqjs5010Xj;
		}
		[CompilerGenerated]
		set
		{
			mLqjs5010Xj = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return BhejsuBWSN9;
		}
		[CompilerGenerated]
		set
		{
			BhejsuBWSN9 = value;
		}
	}

	public string SectionName
	{
		[CompilerGenerated]
		get
		{
			return mMOjs1mc2pk;
		}
		[CompilerGenerated]
		set
		{
			mMOjs1mc2pk = value;
		}
	}

	public ElementId SectionTypeId
	{
		[CompilerGenerated]
		get
		{
			return f90js7ijsD6;
		}
		[CompilerGenerated]
		set
		{
			f90js7ijsD6 = value;
		}
	}

	public string MaterialName
	{
		[CompilerGenerated]
		get
		{
			return l75jsODfEWy;
		}
		[CompilerGenerated]
		set
		{
			l75jsODfEWy = value;
		}
	}

	public ElementId OverrideMaterialId
	{
		[CompilerGenerated]
		get
		{
			return SpmjsqYQnsm;
		}
		[CompilerGenerated]
		set
		{
			SpmjsqYQnsm = value;
		}
	}

	public bool IsSelected
	{
		[CompilerGenerated]
		get
		{
			return Y3Ejsg56Dua;
		}
		[CompilerGenerated]
		set
		{
			Y3Ejsg56Dua = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return Jw0jsaYFDRc;
		}
		[CompilerGenerated]
		set
		{
			Jw0jsaYFDRc = value;
		}
	}

	public double LevelElevation
	{
		[CompilerGenerated]
		get
		{
			return LUujsKwOyAp;
		}
		[CompilerGenerated]
		set
		{
			LUujsKwOyAp = value;
		}
	}

	public string PhysicalIdDisplay
	{
		get
		{
			if (PhysicalId != null && PhysicalId != ElementId.InvalidElementId)
			{
				return PhysicalId.bqynAg4Pog4().ToString();
			}
			return "None";
		}
	}

	internal static bool B6Pp6v6rugj8KlYHIhkN()
	{
		return OJ0LNi6r5Z2xaeXR0qjj == null;
	}
}
