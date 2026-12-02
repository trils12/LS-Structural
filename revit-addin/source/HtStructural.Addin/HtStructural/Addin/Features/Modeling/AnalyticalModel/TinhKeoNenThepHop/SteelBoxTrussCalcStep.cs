using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhKeoNenThepHop;

public sealed class SteelBoxTrussCalcStep
{
	[CompilerGenerated]
	private string PsX9sNnNGXI = string.Empty;

	[CompilerGenerated]
	private string a6c9scVVQSG = string.Empty;

	[CompilerGenerated]
	private string TIU9sTvLHJs = string.Empty;

	[CompilerGenerated]
	private string TkW9s3l4Wx3 = string.Empty;

	[CompilerGenerated]
	private string Waj9sZoAMnI = string.Empty;

	[CompilerGenerated]
	private string R7L9sPfWwwv = string.Empty;

	[CompilerGenerated]
	private SteelBoxTrussCheckState IBM9sRoxhkp;

	[CompilerGenerated]
	private string xWd9sJfCmxf = string.Empty;

	internal static object knE6biQkDMdPB0AY3Q4I;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return PsX9sNnNGXI;
		}
		[CompilerGenerated]
		set
		{
			PsX9sNnNGXI = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return a6c9scVVQSG;
		}
		[CompilerGenerated]
		set
		{
			a6c9scVVQSG = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return TIU9sTvLHJs;
		}
		[CompilerGenerated]
		set
		{
			TIU9sTvLHJs = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return TkW9s3l4Wx3;
		}
		[CompilerGenerated]
		set
		{
			TkW9s3l4Wx3 = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return Waj9sZoAMnI;
		}
		[CompilerGenerated]
		set
		{
			Waj9sZoAMnI = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return R7L9sPfWwwv;
		}
		[CompilerGenerated]
		set
		{
			R7L9sPfWwwv = value;
		}
	}

	public SteelBoxTrussCheckState State
	{
		[CompilerGenerated]
		get
		{
			return IBM9sRoxhkp;
		}
		[CompilerGenerated]
		set
		{
			IBM9sRoxhkp = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return xWd9sJfCmxf;
		}
		[CompilerGenerated]
		set
		{
			xWd9sJfCmxf = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelBoxTrussCheckState.Pass => "ĐẠT", 
		SteelBoxTrussCheckState.Fail => "KHÔNG ĐẠT", 
		_ => "MIỄN KIỂM TRA", 
	};

	internal static bool J55iN6QkbDnuUwRL5Tdg()
	{
		return knE6biQkDMdPB0AY3Q4I == null;
	}
}
