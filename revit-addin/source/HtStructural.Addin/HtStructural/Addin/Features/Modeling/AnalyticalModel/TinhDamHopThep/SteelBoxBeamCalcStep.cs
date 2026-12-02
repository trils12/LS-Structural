using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamHopThep;

public sealed class SteelBoxBeamCalcStep
{
	[CompilerGenerated]
	private string knnxauXIVOR = string.Empty;

	[CompilerGenerated]
	private string pNfxa1pKw3Y = string.Empty;

	[CompilerGenerated]
	private string TFDxa7rjq9n = string.Empty;

	[CompilerGenerated]
	private string ttyxaOYePag = string.Empty;

	[CompilerGenerated]
	private string jh6xaqXGMj4 = string.Empty;

	[CompilerGenerated]
	private string pa1xagbaWYZ = string.Empty;

	[CompilerGenerated]
	private SteelBoxCheckState UG4xaaoA8Mk;

	[CompilerGenerated]
	private string owKxaK1cVmT = string.Empty;

	private static object z1doZF6T5euonydjfMn0;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return knnxauXIVOR;
		}
		[CompilerGenerated]
		set
		{
			knnxauXIVOR = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return pNfxa1pKw3Y;
		}
		[CompilerGenerated]
		set
		{
			pNfxa1pKw3Y = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return TFDxa7rjq9n;
		}
		[CompilerGenerated]
		set
		{
			TFDxa7rjq9n = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return ttyxaOYePag;
		}
		[CompilerGenerated]
		set
		{
			ttyxaOYePag = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return jh6xaqXGMj4;
		}
		[CompilerGenerated]
		set
		{
			jh6xaqXGMj4 = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return pa1xagbaWYZ;
		}
		[CompilerGenerated]
		set
		{
			pa1xagbaWYZ = value;
		}
	}

	public SteelBoxCheckState State
	{
		[CompilerGenerated]
		get
		{
			return UG4xaaoA8Mk;
		}
		[CompilerGenerated]
		set
		{
			UG4xaaoA8Mk = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return owKxaK1cVmT;
		}
		[CompilerGenerated]
		set
		{
			owKxaK1cVmT = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelBoxCheckState.NotRequired => "MIỄN KIỂM TRA", 
		SteelBoxCheckState.Pass => "ĐẠT", 
		SteelBoxCheckState.Fail => "KHÔNG ĐẠT", 
		SteelBoxCheckState.Warning => "CẦN XEM XÉT", 
		_ => "CHƯA KIỂM TRA", 
	};

	internal static bool BA1y8d6Tu1QADiLq3Z9u()
	{
		return z1doZF6T5euonydjfMn0 == null;
	}
}
