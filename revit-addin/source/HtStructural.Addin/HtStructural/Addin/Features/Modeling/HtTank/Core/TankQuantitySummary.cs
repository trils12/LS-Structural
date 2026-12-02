using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace HtStructural.Addin.Features.Modeling.HtTank.Core;

public sealed class TankQuantitySummary
{
	[CompilerGenerated]
	private readonly List<TankQuantityLine> rIaeWo9RkMj = new List<TankQuantityLine>();

	[CompilerGenerated]
	private readonly SortedDictionary<int, double> gXZeWkFGXWW = new SortedDictionary<int, double>();

	[CompilerGenerated]
	private double Q9VeWAcWdOt;

	[CompilerGenerated]
	private double DVIeWFIQqa4;

	[CompilerGenerated]
	private double MAqeWY7WKGh;

	private static object HNHCagQTz79cNBegE79C;

	public List<TankQuantityLine> Lines
	{
		[CompilerGenerated]
		get
		{
			return rIaeWo9RkMj;
		}
	}

	public SortedDictionary<int, double> RebarByDia
	{
		[CompilerGenerated]
		get
		{
			return gXZeWkFGXWW;
		}
	}

	public double ConcreteVolume
	{
		[CompilerGenerated]
		get
		{
			return Q9VeWAcWdOt;
		}
		[CompilerGenerated]
		set
		{
			Q9VeWAcWdOt = value;
		}
	}

	public double RebarWeight
	{
		[CompilerGenerated]
		get
		{
			return DVIeWFIQqa4;
		}
		[CompilerGenerated]
		set
		{
			DVIeWFIQqa4 = value;
		}
	}

	public double SteelRatio
	{
		[CompilerGenerated]
		get
		{
			return MAqeWY7WKGh;
		}
		[CompilerGenerated]
		set
		{
			MAqeWY7WKGh = value;
		}
	}

	public string ToText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (TankQuantityLine line in Lines)
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,-10} {1,-34} {2,10:0.###} {3}", line.Category, line.Name, line.Quantity, line.Unit));
		}
		return stringBuilder.ToString();
	}

	internal static bool qmQUC5Q3V3Bem3oLGPqm()
	{
		return HNHCagQTz79cNBegE79C == null;
	}
}
