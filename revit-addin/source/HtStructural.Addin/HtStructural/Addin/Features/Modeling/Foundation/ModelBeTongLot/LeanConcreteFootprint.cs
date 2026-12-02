using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Foundation.ModelBeTongLot;

public class LeanConcreteFootprint
{
	[CompilerGenerated]
	private bool KdveXJ9seZe = true;

	[CompilerGenerated]
	private ElementId PrweXDj8QrP;

	[CompilerGenerated]
	private double a2jeXbBOHP9;

	[CompilerGenerated]
	private List<FootprintEdge> dNjeXvNWkl0 = new List<FootprintEdge>();

	private static object ftsTDsQNBesxTqg0r6tC;

	public bool IsActive
	{
		[CompilerGenerated]
		get
		{
			return KdveXJ9seZe;
		}
		[CompilerGenerated]
		set
		{
			KdveXJ9seZe = value;
		}
	}

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return PrweXDj8QrP;
		}
		[CompilerGenerated]
		set
		{
			PrweXDj8QrP = value;
		}
	}

	public double BottomElevation
	{
		[CompilerGenerated]
		get
		{
			return a2jeXbBOHP9;
		}
		[CompilerGenerated]
		set
		{
			a2jeXbBOHP9 = value;
		}
	}

	public List<FootprintEdge> Edges
	{
		[CompilerGenerated]
		get
		{
			return dNjeXvNWkl0;
		}
		[CompilerGenerated]
		set
		{
			dNjeXvNWkl0 = value;
		}
	}

	public double CenterX
	{
		get
		{
			if (Edges.Count > 0)
			{
				return Edges.Average((FootprintEdge e) => (e.StartX + e.EndX) / 2.0);
			}
			return 0.0;
		}
	}

	public double CenterY
	{
		get
		{
			if (Edges.Count > 0)
			{
				return Edges.Average((FootprintEdge e) => (e.StartY + e.EndY) / 2.0);
			}
			return 0.0;
		}
	}

	internal static bool EaSm0fQNGu13IaF1Xpw0()
	{
		return ftsTDsQNBesxTqg0r6tC == null;
	}
}
