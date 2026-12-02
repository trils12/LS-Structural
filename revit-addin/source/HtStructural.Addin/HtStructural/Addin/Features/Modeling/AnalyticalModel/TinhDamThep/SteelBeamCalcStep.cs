using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamCalcStep
{
	[CompilerGenerated]
	private string SgKxFzMT0tu = string.Empty;

	[CompilerGenerated]
	private string ChPxYVRurAW = string.Empty;

	[CompilerGenerated]
	private string zLFxYnOT1A7 = string.Empty;

	[CompilerGenerated]
	private string mH2xYs0Ylh7 = string.Empty;

	[CompilerGenerated]
	private string ftUxYHJ8axq = string.Empty;

	[CompilerGenerated]
	private string wmsxYU4CwIi = string.Empty;

	[CompilerGenerated]
	private SteelBeamCheckState rShxYLNldcG;

	[CompilerGenerated]
	private string zMjxYCroY6L = string.Empty;

	internal static object B3TVrP6ZyaZppdASgM80;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return SgKxFzMT0tu;
		}
		[CompilerGenerated]
		set
		{
			SgKxFzMT0tu = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return ChPxYVRurAW;
		}
		[CompilerGenerated]
		set
		{
			ChPxYVRurAW = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return zLFxYnOT1A7;
		}
		[CompilerGenerated]
		set
		{
			zLFxYnOT1A7 = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return mH2xYs0Ylh7;
		}
		[CompilerGenerated]
		set
		{
			mH2xYs0Ylh7 = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return ftUxYHJ8axq;
		}
		[CompilerGenerated]
		set
		{
			ftUxYHJ8axq = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return wmsxYU4CwIi;
		}
		[CompilerGenerated]
		set
		{
			wmsxYU4CwIi = value;
		}
	}

	public SteelBeamCheckState State
	{
		[CompilerGenerated]
		get
		{
			return rShxYLNldcG;
		}
		[CompilerGenerated]
		set
		{
			rShxYLNldcG = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return zMjxYCroY6L;
		}
		[CompilerGenerated]
		set
		{
			zMjxYCroY6L = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelBeamCheckState.NotRequired => "MIỄN KIỂM TRA", 
		SteelBeamCheckState.Pass => "ĐẠT", 
		SteelBeamCheckState.Fail => "KHÔNG ĐẠT", 
		SteelBeamCheckState.Review => "CẦN XEM XÉT", 
		_ => "CHƯA KIỂM TRA", 
	};

	internal static bool yxfGgn6ZSKdSw7nTYi0L()
	{
		return B3TVrP6ZyaZppdASgM80 == null;
	}
}
