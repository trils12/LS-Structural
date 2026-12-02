using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TaiDongdat;

public class ModalStoryForce
{
	[CompilerGenerated]
	private int WtcxlGouaLn;

	[CompilerGenerated]
	private string tBjxlhe4Bjn = "";

	[CompilerGenerated]
	private double BKixlwT7csf;

	[CompilerGenerated]
	private double UaMxlQyBmJ4;

	[CompilerGenerated]
	private double jfqxl6wdBxZ;

	[CompilerGenerated]
	private double BTvxlrM30KK;

	private static object dCljJ56COUXjeKEBaNq2;

	public int Stt
	{
		[CompilerGenerated]
		get
		{
			return WtcxlGouaLn;
		}
		[CompilerGenerated]
		set
		{
			WtcxlGouaLn = value;
		}
	}

	public string StoryName
	{
		[CompilerGenerated]
		get
		{
			return tBjxlhe4Bjn;
		}
		[CompilerGenerated]
		set
		{
			tBjxlhe4Bjn = value;
		}
	}

	public double Elevation
	{
		[CompilerGenerated]
		get
		{
			return BKixlwT7csf;
		}
		[CompilerGenerated]
		set
		{
			BKixlwT7csf = value;
		}
	}

	public double Mass
	{
		[CompilerGenerated]
		get
		{
			return UaMxlQyBmJ4;
		}
		[CompilerGenerated]
		set
		{
			UaMxlQyBmJ4 = value;
		}
	}

	public double Phi
	{
		[CompilerGenerated]
		get
		{
			return jfqxl6wdBxZ;
		}
		[CompilerGenerated]
		set
		{
			jfqxl6wdBxZ = value;
		}
	}

	public double MPhi => Math.Round(Mass * Phi, 3);

	public double MPhi2 => Math.Round(Mass * Phi * Phi, 3);

	public double Force
	{
		[CompilerGenerated]
		get
		{
			return BTvxlrM30KK;
		}
		[CompilerGenerated]
		set
		{
			BTvxlrM30KK = value;
		}
	}

	internal static bool Y1tJkS6Cqxg51IwbDvQt()
	{
		return dCljJ56COUXjeKEBaNq2 == null;
	}
}
