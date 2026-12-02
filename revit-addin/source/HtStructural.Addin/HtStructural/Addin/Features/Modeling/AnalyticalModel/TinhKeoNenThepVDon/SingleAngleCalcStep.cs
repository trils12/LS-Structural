using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepVDon;

public sealed class SingleAngleCalcStep
{
	[CompilerGenerated]
	private string IYJMogj5MuY = string.Empty;

	[CompilerGenerated]
	private string KCVMoaZYeRd = string.Empty;

	[CompilerGenerated]
	private string Jq6MoK50Bbp = string.Empty;

	[CompilerGenerated]
	private string oNdMoEan6vd = string.Empty;

	[CompilerGenerated]
	private string fehMo40FalT = string.Empty;

	[CompilerGenerated]
	private string lYJMooXqKjf = string.Empty;

	[CompilerGenerated]
	private SingleAngleTrussCheckState feRMokjrUhF;

	[CompilerGenerated]
	private string OycMoAKxTQl = string.Empty;

	private static object pTy9dAQEyv7rBsvgcfSi;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return IYJMogj5MuY;
		}
		[CompilerGenerated]
		set
		{
			IYJMogj5MuY = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return KCVMoaZYeRd;
		}
		[CompilerGenerated]
		set
		{
			KCVMoaZYeRd = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return Jq6MoK50Bbp;
		}
		[CompilerGenerated]
		set
		{
			Jq6MoK50Bbp = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return oNdMoEan6vd;
		}
		[CompilerGenerated]
		set
		{
			oNdMoEan6vd = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return fehMo40FalT;
		}
		[CompilerGenerated]
		set
		{
			fehMo40FalT = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return lYJMooXqKjf;
		}
		[CompilerGenerated]
		set
		{
			lYJMooXqKjf = value;
		}
	}

	public SingleAngleTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return feRMokjrUhF;
		}
		[CompilerGenerated]
		set
		{
			feRMokjrUhF = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return OycMoAKxTQl;
		}
		[CompilerGenerated]
		set
		{
			OycMoAKxTQl = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SingleAngleTrussCheckState.Pass => "ĐẠT", 
		SingleAngleTrussCheckState.Fail => "KHÔNG ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	internal static bool InnB9EQEShmPkHvYki62()
	{
		return pTy9dAQEyv7rBsvgcfSi == null;
	}
}
