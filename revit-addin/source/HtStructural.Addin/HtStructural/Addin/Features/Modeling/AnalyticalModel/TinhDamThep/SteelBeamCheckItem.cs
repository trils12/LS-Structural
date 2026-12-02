using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThep;

public sealed class SteelBeamCheckItem
{
	[CompilerGenerated]
	private string vNfxFOgbWF9 = string.Empty;

	[CompilerGenerated]
	private string QMSxFql9qO3 = string.Empty;

	[CompilerGenerated]
	private string uDbxFgcTgGx = string.Empty;

	[CompilerGenerated]
	private string eCWxFaxhsWk = string.Empty;

	[CompilerGenerated]
	private string ujuxFKn5aCg = string.Empty;

	[CompilerGenerated]
	private string OqhxFEhcP4W = string.Empty;

	[CompilerGenerated]
	private string DjxxF47o216 = string.Empty;

	[CompilerGenerated]
	private double? BnfxFonmYNh;

	[CompilerGenerated]
	private string Gx7xFkyns26 = string.Empty;

	[CompilerGenerated]
	private string B0SxFAKrsyX = string.Empty;

	[CompilerGenerated]
	private string mG8xFFoFHyy = string.Empty;

	[CompilerGenerated]
	private string J3yxFYCMKLQ = string.Empty;

	[CompilerGenerated]
	private SteelBeamCheckState z0AxFdHFuqq;

	internal static object Rd05No6Z2qmTp6OveAi3;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return vNfxFOgbWF9;
		}
		[CompilerGenerated]
		set
		{
			vNfxFOgbWF9 = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return QMSxFql9qO3;
		}
		[CompilerGenerated]
		set
		{
			QMSxFql9qO3 = value;
		}
	}

	public string Symbol
	{
		[CompilerGenerated]
		get
		{
			return uDbxFgcTgGx;
		}
		[CompilerGenerated]
		set
		{
			uDbxFgcTgGx = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return eCWxFaxhsWk;
		}
		[CompilerGenerated]
		set
		{
			eCWxFaxhsWk = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return ujuxFKn5aCg;
		}
		[CompilerGenerated]
		set
		{
			ujuxFKn5aCg = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return OqhxFEhcP4W;
		}
		[CompilerGenerated]
		set
		{
			OqhxFEhcP4W = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return DjxxF47o216;
		}
		[CompilerGenerated]
		set
		{
			DjxxF47o216 = value;
		}
	}

	public double? Ratio
	{
		[CompilerGenerated]
		get
		{
			return BnfxFonmYNh;
		}
		[CompilerGenerated]
		set
		{
			BnfxFonmYNh = value;
		}
	}

	public double DisplayRatio => Math.Min(Math.Max(Ratio.GetValueOrDefault(), 0.0), 1.5);

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return Gx7xFkyns26;
		}
		[CompilerGenerated]
		set
		{
			Gx7xFkyns26 = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return B0SxFAKrsyX;
		}
		[CompilerGenerated]
		set
		{
			B0SxFAKrsyX = value;
		}
	}

	public string CompareText
	{
		[CompilerGenerated]
		get
		{
			return mG8xFFoFHyy;
		}
		[CompilerGenerated]
		set
		{
			mG8xFFoFHyy = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return J3yxFYCMKLQ;
		}
		[CompilerGenerated]
		set
		{
			J3yxFYCMKLQ = value;
		}
	}

	public SteelBeamCheckState State
	{
		[CompilerGenerated]
		get
		{
			return z0AxFdHFuqq;
		}
		[CompilerGenerated]
		set
		{
			z0AxFdHFuqq = value;
		}
	}

	public string RatioPercentText
	{
		get
		{
			if (!Ratio.HasValue)
			{
				return string.Empty;
			}
			return $"({Ratio.Value * 100.0:F0}%)";
		}
	}

	public string StatusText => State switch
	{
		SteelBeamCheckState.NotRequired => "MIỄN KIỂM TRA", 
		SteelBeamCheckState.Pass => "ĐẠT", 
		SteelBeamCheckState.Fail => "KHÔNG ĐẠT", 
		SteelBeamCheckState.Review => "CẦN XEM XÉT", 
		_ => "CHƯA KIỂM TRA", 
	};

	internal static bool Ac0b606ZfekaoHRlm3au()
	{
		return Rd05No6Z2qmTp6OveAi3 == null;
	}
}
