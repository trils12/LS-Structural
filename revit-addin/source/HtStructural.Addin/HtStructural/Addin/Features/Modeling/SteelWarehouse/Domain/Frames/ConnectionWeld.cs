using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class ConnectionWeld
{
	[CompilerGenerated]
	private readonly string UTmM75ZI4Ai;

	[CompilerGenerated]
	private readonly double S0tM7uIaRrF;

	[CompilerGenerated]
	private readonly double Y2kM71cJV9C;

	private static object GfmP7SQgqIuusRVhPRpW;

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return UTmM75ZI4Ai;
		}
	}

	public double SizeMm
	{
		[CompilerGenerated]
		get
		{
			return S0tM7uIaRrF;
		}
	}

	public double LengthMm
	{
		[CompilerGenerated]
		get
		{
			return Y2kM71cJV9C;
		}
	}

	public ConnectionWeld(string string_1, double double_2, double double_3)
	{
		UTmM75ZI4Ai = string_1;
		S0tM7uIaRrF = double_2;
		Y2kM71cJV9C = double_3;
		if (!(double_2 > 0.0) || !(double_3 > 0.0))
		{
			throw new ArgumentOutOfRangeException("sizeMm");
		}
	}

	internal static bool T5xeFOQggSbP3phbpInf()
	{
		return GfmP7SQgqIuusRVhPRpW == null;
	}
}
