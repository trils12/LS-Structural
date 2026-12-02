using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.PileNumber;

public class PileNumberPreviewItem : ObservableObject
{
	[CompilerGenerated]
	private ElementId T7bUwhqXTNm;

	[CompilerGenerated]
	private string OHNUwwlJbIE;

	[CompilerGenerated]
	private ElementId k5eUwQwV521;

	[CompilerGenerated]
	private string CtcUw6cbpke;

	[CompilerGenerated]
	private string j2HUwrOOYZd;

	[CompilerGenerated]
	private string f2pUwXxsGsL;

	private string Sc7Uw0GAp4A;

	[CompilerGenerated]
	private double e6ZUw2Yqvb6;

	[CompilerGenerated]
	private double q0wUwft6hIq;

	private static object YOoN6Uwvu2QIpMveZ5TV;

	public ElementId PileId
	{
		[CompilerGenerated]
		get
		{
			return T7bUwhqXTNm;
		}
		[CompilerGenerated]
		set
		{
			T7bUwhqXTNm = value;
		}
	}

	public string PileName
	{
		[CompilerGenerated]
		get
		{
			return OHNUwwlJbIE;
		}
		[CompilerGenerated]
		set
		{
			OHNUwwlJbIE = value;
		}
	}

	public ElementId CapId
	{
		[CompilerGenerated]
		get
		{
			return k5eUwQwV521;
		}
		[CompilerGenerated]
		set
		{
			k5eUwQwV521 = value;
		}
	}

	public string CapName
	{
		[CompilerGenerated]
		get
		{
			return CtcUw6cbpke;
		}
		[CompilerGenerated]
		set
		{
			CtcUw6cbpke = value;
		}
	}

	public string CapMark
	{
		[CompilerGenerated]
		get
		{
			return j2HUwrOOYZd;
		}
		[CompilerGenerated]
		set
		{
			j2HUwrOOYZd = value;
		}
	}

	public string OldMark
	{
		[CompilerGenerated]
		get
		{
			return f2pUwXxsGsL;
		}
		[CompilerGenerated]
		set
		{
			f2pUwXxsGsL = value;
		}
	}

	public string NewMark
	{
		get
		{
			return Sc7Uw0GAp4A;
		}
		set
		{
			if (Sc7Uw0GAp4A != value)
			{
				Sc7Uw0GAp4A = value;
				OnPropertyChanged("NewMark");
			}
		}
	}

	public double GlobalX
	{
		[CompilerGenerated]
		get
		{
			return e6ZUw2Yqvb6;
		}
		[CompilerGenerated]
		set
		{
			e6ZUw2Yqvb6 = value;
		}
	}

	public double GlobalY
	{
		[CompilerGenerated]
		get
		{
			return q0wUwft6hIq;
		}
		[CompilerGenerated]
		set
		{
			q0wUwft6hIq = value;
		}
	}

	internal static bool MERC0kwv1mWdAFOig6fZ()
	{
		return YOoN6Uwvu2QIpMveZ5TV == null;
	}
}
