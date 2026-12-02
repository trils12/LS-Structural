using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public sealed class FemModelEditResult
{
	[CompilerGenerated]
	private readonly List<HtBeam> XelNyLfcqLb = new List<HtBeam>();

	[CompilerGenerated]
	private readonly List<HtColumn> RnMNyC3N2KI = new List<HtColumn>();

	[CompilerGenerated]
	private readonly List<HtSlab> TrnNyiMEigx = new List<HtSlab>();

	[CompilerGenerated]
	private readonly List<HtWall> hs9Nyeeahhi = new List<HtWall>();

	[CompilerGenerated]
	private readonly List<string> yDLNyloIHlL = new List<string>();

	[CompilerGenerated]
	private readonly List<string> cOHNyMg4Ca8 = new List<string>();

	[CompilerGenerated]
	private readonly List<string> FVFNy9qi9pH = new List<string>();

	internal static object cJSxVR6Apj8ujioYScCv;

	public List<HtBeam> Beams
	{
		[CompilerGenerated]
		get
		{
			return XelNyLfcqLb;
		}
	}

	public List<HtColumn> Columns
	{
		[CompilerGenerated]
		get
		{
			return RnMNyC3N2KI;
		}
	}

	public List<HtSlab> Slabs
	{
		[CompilerGenerated]
		get
		{
			return TrnNyiMEigx;
		}
	}

	public List<HtWall> Walls
	{
		[CompilerGenerated]
		get
		{
			return hs9Nyeeahhi;
		}
	}

	public List<string> Skipped
	{
		[CompilerGenerated]
		get
		{
			return yDLNyloIHlL;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return cOHNyMg4Ca8;
		}
	}

	public List<string> Errors
	{
		[CompilerGenerated]
		get
		{
			return FVFNy9qi9pH;
		}
	}

	public bool Ok => Errors.Count == 0;

	public int CreatedCount => Beams.Count + Columns.Count + Slabs.Count + Walls.Count;

	public string Message
	{
		get
		{
			if (Errors.Count <= 0)
			{
				if (Skipped.Count > 0)
				{
					return Skipped[0];
				}
				return string.Empty;
			}
			return Errors[0];
		}
	}

	public void Merge(FemModelEditResult other)
	{
		Beams.AddRange(other.Beams);
		Columns.AddRange(other.Columns);
		Slabs.AddRange(other.Slabs);
		Walls.AddRange(other.Walls);
		Skipped.AddRange(other.Skipped);
		Warnings.AddRange(other.Warnings);
		Errors.AddRange(other.Errors);
	}

	internal FemModelEditResult Fail(string message)
	{
		Errors.Add(message);
		return this;
	}

	internal FemModelEditResult C1qNyUbHvpu(string string_0)
	{
		Skipped.Add(string_0);
		return this;
	}

	internal static bool algmQ36At62tGeJx7C1F()
	{
		return cJSxVR6Apj8ujioYScCv == null;
	}
}
