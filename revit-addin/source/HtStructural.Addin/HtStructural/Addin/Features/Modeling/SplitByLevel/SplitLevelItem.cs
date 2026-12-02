using System;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public sealed class SplitLevelItem : ObservableObject
{
	private bool jvwlbpl2Us6;

	[CompilerGenerated]
	private ElementId Jd1lbtK3tqF = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string YhIlbzfQYNZ = string.Empty;

	[CompilerGenerated]
	private double mH3lvVuogVr;

	[CompilerGenerated]
	private bool hrslvn3GN54;

	[CompilerGenerated]
	private Action? u9ilvsfFVIj;

	private static object pYMdOsQw0iD3KTo3hnAP;

	public ElementId LevelId
	{
		[CompilerGenerated]
		get
		{
			return Jd1lbtK3tqF;
		}
		[CompilerGenerated]
		set
		{
			Jd1lbtK3tqF = value;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return YhIlbzfQYNZ;
		}
		[CompilerGenerated]
		set
		{
			YhIlbzfQYNZ = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return mH3lvVuogVr;
		}
		[CompilerGenerated]
		set
		{
			mH3lvVuogVr = value;
		}
	}

	public double ElevationMm => Elevation * 304.8;

	public bool IsDuplicateElevation
	{
		[CompilerGenerated]
		get
		{
			return hrslvn3GN54;
		}
		[CompilerGenerated]
		set
		{
			hrslvn3GN54 = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return jvwlbpl2Us6;
		}
		set
		{
			if (jvwlbpl2Us6 != value)
			{
				jvwlbpl2Us6 = value;
				OnPropertyChanged("IsSelected");
				SelectionChanged?.Invoke();
			}
		}
	}

	public Action? SelectionChanged
	{
		[CompilerGenerated]
		get
		{
			return u9ilvsfFVIj;
		}
		[CompilerGenerated]
		set
		{
			u9ilvsfFVIj = value;
		}
	}

	internal static bool TM5kW0Qw2Mf6GHyQ472D()
	{
		return pYMdOsQw0iD3KTo3hnAP == null;
	}
}
