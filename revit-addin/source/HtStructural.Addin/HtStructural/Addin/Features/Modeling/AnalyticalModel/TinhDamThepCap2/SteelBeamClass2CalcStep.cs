using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public sealed class SteelBeamClass2CalcStep
{
	[CompilerGenerated]
	private string Kwqxo9c7lMK = string.Empty;

	[CompilerGenerated]
	private string HNVxoxkZ6yc = string.Empty;

	[CompilerGenerated]
	private string ClNxomQA8ra = string.Empty;

	[CompilerGenerated]
	private string nUVxoj21TaU = string.Empty;

	[CompilerGenerated]
	private string nXUxoNlBDU9 = string.Empty;

	[CompilerGenerated]
	private string rqsxocamkfo = string.Empty;

	[CompilerGenerated]
	private SteelBeamCheckState YDnxoT1B4Ww;

	[CompilerGenerated]
	private string Mchxo3KyYeG = string.Empty;

	private static object MyGwQt63WYxKKgUQJkIN;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return Kwqxo9c7lMK;
		}
		[CompilerGenerated]
		set
		{
			Kwqxo9c7lMK = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return HNVxoxkZ6yc;
		}
		[CompilerGenerated]
		set
		{
			HNVxoxkZ6yc = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return ClNxomQA8ra;
		}
		[CompilerGenerated]
		set
		{
			ClNxomQA8ra = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return nUVxoj21TaU;
		}
		[CompilerGenerated]
		set
		{
			nUVxoj21TaU = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return nXUxoNlBDU9;
		}
		[CompilerGenerated]
		set
		{
			nXUxoNlBDU9 = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return rqsxocamkfo;
		}
		[CompilerGenerated]
		set
		{
			rqsxocamkfo = value;
		}
	}

	public SteelBeamCheckState State
	{
		[CompilerGenerated]
		get
		{
			return YDnxoT1B4Ww;
		}
		[CompilerGenerated]
		set
		{
			YDnxoT1B4Ww = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return Mchxo3KyYeG;
		}
		[CompilerGenerated]
		set
		{
			Mchxo3KyYeG = value;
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

	internal static bool GTHygc6387ZBE1UmbQxb()
	{
		return MyGwQt63WYxKKgUQJkIN == null;
	}
}
