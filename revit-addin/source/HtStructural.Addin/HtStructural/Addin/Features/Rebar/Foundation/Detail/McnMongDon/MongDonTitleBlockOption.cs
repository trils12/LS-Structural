using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public class MongDonTitleBlockOption : ObservableObject
{
	[CompilerGenerated]
	private ElementId j7MiJskwgG2 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string d9MiJH4RCxh = "";

	[CompilerGenerated]
	private string XU1iJUkXme9 = "";

	[CompilerGenerated]
	private double klYiJLQbwXk = 420.0;

	[CompilerGenerated]
	private double i6uiJCBUJvG = 297.0;

	[CompilerGenerated]
	private double I7uiJiLll0C = 0.055;

	[CompilerGenerated]
	private double NUSiJeiutPb = 0.065;

	[CompilerGenerated]
	private double qPRiJliQ4WM = 0.825;

	[CompilerGenerated]
	private double N33iJM0vS89 = 0.935;

	private static object QpbeKBQVKKPBqe79NThN;

	public ElementId SymbolId
	{
		[CompilerGenerated]
		get
		{
			return j7MiJskwgG2;
		}
		[CompilerGenerated]
		set
		{
			j7MiJskwgG2 = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return d9MiJH4RCxh;
		}
		[CompilerGenerated]
		set
		{
			d9MiJH4RCxh = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return XU1iJUkXme9;
		}
		[CompilerGenerated]
		set
		{
			XU1iJUkXme9 = value;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return klYiJLQbwXk;
		}
		[CompilerGenerated]
		set
		{
			klYiJLQbwXk = value;
		}
	}

	public double HeightMm
	{
		[CompilerGenerated]
		get
		{
			return i6uiJCBUJvG;
		}
		[CompilerGenerated]
		set
		{
			i6uiJCBUJvG = value;
		}
	}

	public double InnerMinXRatio
	{
		[CompilerGenerated]
		get
		{
			return I7uiJiLll0C;
		}
		[CompilerGenerated]
		set
		{
			I7uiJiLll0C = value;
		}
	}

	public double InnerMinYRatio
	{
		[CompilerGenerated]
		get
		{
			return NUSiJeiutPb;
		}
		[CompilerGenerated]
		set
		{
			NUSiJeiutPb = value;
		}
	}

	public double InnerMaxXRatio
	{
		[CompilerGenerated]
		get
		{
			return qPRiJliQ4WM;
		}
		[CompilerGenerated]
		set
		{
			qPRiJliQ4WM = value;
		}
	}

	public double InnerMaxYRatio
	{
		[CompilerGenerated]
		get
		{
			return N33iJM0vS89;
		}
		[CompilerGenerated]
		set
		{
			N33iJM0vS89 = value;
		}
	}

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(FamilyName))
			{
				return $"{FamilyName} : {TypeName} ({WidthMm:F0}x{HeightMm:F0}mm)";
			}
			return TypeName;
		}
	}

	internal static bool OKfB3mQVEiLIikXGNs6A()
	{
		return QpbeKBQVKKPBqe79NThN == null;
	}
}
