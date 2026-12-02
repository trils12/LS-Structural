using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepOng;

public sealed class SteelPipeTrussCalcStep
{
	[CompilerGenerated]
	private string zkYMt5GQHmG = string.Empty;

	[CompilerGenerated]
	private string bYhMtuo1qaO = string.Empty;

	[CompilerGenerated]
	private string PVpMt1QSL7q = string.Empty;

	[CompilerGenerated]
	private string Yw8Mt7iflcO = string.Empty;

	[CompilerGenerated]
	private string nVMMtOOc15J = string.Empty;

	[CompilerGenerated]
	private string EpYMtqFQupd = string.Empty;

	[CompilerGenerated]
	private SteelPipeTrussCheckState hlBMtgM08Zo;

	[CompilerGenerated]
	private string hJZMta9SdJB = string.Empty;

	private static object Ti8ExnQohpxEKJmI3vtE;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return zkYMt5GQHmG;
		}
		[CompilerGenerated]
		set
		{
			zkYMt5GQHmG = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return bYhMtuo1qaO;
		}
		[CompilerGenerated]
		set
		{
			bYhMtuo1qaO = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return PVpMt1QSL7q;
		}
		[CompilerGenerated]
		set
		{
			PVpMt1QSL7q = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return Yw8Mt7iflcO;
		}
		[CompilerGenerated]
		set
		{
			Yw8Mt7iflcO = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return nVMMtOOc15J;
		}
		[CompilerGenerated]
		set
		{
			nVMMtOOc15J = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return EpYMtqFQupd;
		}
		[CompilerGenerated]
		set
		{
			EpYMtqFQupd = value;
		}
	}

	public SteelPipeTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return hlBMtgM08Zo;
		}
		[CompilerGenerated]
		set
		{
			hlBMtgM08Zo = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return hJZMta9SdJB;
		}
		[CompilerGenerated]
		set
		{
			hJZMta9SdJB = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelPipeTrussCheckState.Fail => "KHÔNG ĐẠT", 
		SteelPipeTrussCheckState.Pass => "ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	internal static bool GTHe9oQowhyRHh3ih4tY()
	{
		return Ti8ExnQohpxEKJmI3vtE == null;
	}
}
