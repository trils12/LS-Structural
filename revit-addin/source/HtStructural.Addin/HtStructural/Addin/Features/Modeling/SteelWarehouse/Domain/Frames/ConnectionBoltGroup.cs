using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class ConnectionBoltGroup
{
	[CompilerGenerated]
	private readonly string aQAM70AQjsS;

	[CompilerGenerated]
	private readonly double JJ5M72p0RjO;

	[CompilerGenerated]
	private readonly int NkfM7fuQS6T;

	[CompilerGenerated]
	private readonly int QfqM7Ipu5Mw;

	[CompilerGenerated]
	private readonly double gLwM7ydQsLM;

	[CompilerGenerated]
	private readonly double qYvM7SHMHrc;

	internal static object y4uRULQg1EyJUs1P0Jvg;

	public string Grade
	{
		[CompilerGenerated]
		get
		{
			return aQAM70AQjsS;
		}
	}

	public double DiameterMm
	{
		[CompilerGenerated]
		get
		{
			return JJ5M72p0RjO;
		}
	}

	public int Rows
	{
		[CompilerGenerated]
		get
		{
			return NkfM7fuQS6T;
		}
	}

	public int Columns
	{
		[CompilerGenerated]
		get
		{
			return QfqM7Ipu5Mw;
		}
	}

	public double PitchMm
	{
		[CompilerGenerated]
		get
		{
			return gLwM7ydQsLM;
		}
	}

	public double GaugeMm
	{
		[CompilerGenerated]
		get
		{
			return qYvM7SHMHrc;
		}
	}

	public int Quantity => Rows * Columns;

	public ConnectionBoltGroup(string string_1, double double_3, int int_2, int int_3, double double_4, double double_5)
	{
		aQAM70AQjsS = string_1;
		JJ5M72p0RjO = double_3;
		NkfM7fuQS6T = int_2;
		QfqM7Ipu5Mw = int_3;
		gLwM7ydQsLM = double_4;
		qYvM7SHMHrc = double_5;
		if (!(double_3 > 0.0) || int_2 < 1 || int_3 < 1 || double_4 <= 0.0 || double_5 <= 0.0)
		{
			throw new ArgumentOutOfRangeException("diameterMm");
		}
	}

	internal static bool sL9QVJQg7QmuYm5Ly4VC()
	{
		return y4uRULQg1EyJUs1P0Jvg == null;
	}
}
