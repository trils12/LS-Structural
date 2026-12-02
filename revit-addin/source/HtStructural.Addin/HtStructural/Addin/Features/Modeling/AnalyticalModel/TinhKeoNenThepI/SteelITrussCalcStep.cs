using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepI;

public sealed class SteelITrussCalcStep
{
	[CompilerGenerated]
	private string XU2MKM6ORNr = string.Empty;

	[CompilerGenerated]
	private string qAxMK97ivjn = string.Empty;

	[CompilerGenerated]
	private string dmyMKxa3WOf = string.Empty;

	[CompilerGenerated]
	private string BdlMKmmEut4 = string.Empty;

	[CompilerGenerated]
	private string hGeMKjB9Ln5 = string.Empty;

	[CompilerGenerated]
	private string pnuMKNgBsVr = string.Empty;

	[CompilerGenerated]
	private SteelITrussCheckState kPMMKcxU0XH;

	[CompilerGenerated]
	private string Mo9MKTk9NVU = string.Empty;

	private static object O3rYgKQKugqxVMAqmCuA;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return XU2MKM6ORNr;
		}
		[CompilerGenerated]
		set
		{
			XU2MKM6ORNr = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return qAxMK97ivjn;
		}
		[CompilerGenerated]
		set
		{
			qAxMK97ivjn = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return dmyMKxa3WOf;
		}
		[CompilerGenerated]
		set
		{
			dmyMKxa3WOf = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return BdlMKmmEut4;
		}
		[CompilerGenerated]
		set
		{
			BdlMKmmEut4 = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return hGeMKjB9Ln5;
		}
		[CompilerGenerated]
		set
		{
			hGeMKjB9Ln5 = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return pnuMKNgBsVr;
		}
		[CompilerGenerated]
		set
		{
			pnuMKNgBsVr = value;
		}
	}

	public SteelITrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return kPMMKcxU0XH;
		}
		[CompilerGenerated]
		set
		{
			kPMMKcxU0XH = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return Mo9MKTk9NVU;
		}
		[CompilerGenerated]
		set
		{
			Mo9MKTk9NVU = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelITrussCheckState.Pass => "ĐẠT", 
		SteelITrussCheckState.Fail => "KHÔNG ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	internal static bool Op2gKYQK1bp0jEphER5K()
	{
		return O3rYgKQKugqxVMAqmCuA == null;
	}
}
