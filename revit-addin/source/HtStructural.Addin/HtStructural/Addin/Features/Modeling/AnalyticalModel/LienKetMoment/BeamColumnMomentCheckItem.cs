using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LienKetMoment;

public sealed class BeamColumnMomentCheckItem
{
	[CompilerGenerated]
	private int BIexQHJDby8;

	[CompilerGenerated]
	private string jthxQUA5fZT;

	[CompilerGenerated]
	private string KnbxQL8JW9S;

	[CompilerGenerated]
	private string GuCxQCyisX8;

	[CompilerGenerated]
	private string hm8xQi6N8MB;

	[CompilerGenerated]
	private string RYHxQevOXfP;

	[CompilerGenerated]
	private string Ng1xQlQIT6Z = "";

	[CompilerGenerated]
	private string M65xQMsLDnQ = "";

	[CompilerGenerated]
	private double QfvxQ9hZFml;

	[CompilerGenerated]
	private MomentCheckState Al1xQxgCX1m;

	[CompilerGenerated]
	private string JsNxQmL44rZ;

	private static object jGuufK6xJLeurdZhEmaZ;

	public int Stt
	{
		[CompilerGenerated]
		get
		{
			return BIexQHJDby8;
		}
		[CompilerGenerated]
		set
		{
			BIexQHJDby8 = value;
		}
	}

	public int Index => Stt;

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return jthxQUA5fZT;
		}
		[CompilerGenerated]
		set
		{
			jthxQUA5fZT = value;
		}
	}

	public string Name => Title;

	public string StandardClause
	{
		[CompilerGenerated]
		get
		{
			return KnbxQL8JW9S;
		}
		[CompilerGenerated]
		set
		{
			KnbxQL8JW9S = value;
		}
	}

	public string Clause => StandardClause;

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return GuCxQCyisX8;
		}
		[CompilerGenerated]
		set
		{
			GuCxQCyisX8 = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return hm8xQi6N8MB;
		}
		[CompilerGenerated]
		set
		{
			hm8xQi6N8MB = value;
		}
	}

	public string ResultComparison
	{
		[CompilerGenerated]
		get
		{
			return RYHxQevOXfP;
		}
		[CompilerGenerated]
		set
		{
			RYHxQevOXfP = value;
		}
	}

	public string Demand
	{
		[CompilerGenerated]
		get
		{
			return Ng1xQlQIT6Z;
		}
		[CompilerGenerated]
		set
		{
			Ng1xQlQIT6Z = value;
		}
	}

	public string Capacity
	{
		[CompilerGenerated]
		get
		{
			return M65xQMsLDnQ;
		}
		[CompilerGenerated]
		set
		{
			M65xQMsLDnQ = value;
		}
	}

	public double Ratio
	{
		[CompilerGenerated]
		get
		{
			return QfvxQ9hZFml;
		}
		[CompilerGenerated]
		set
		{
			QfvxQ9hZFml = value;
		}
	}

	public string RatioText
	{
		get
		{
			if (State != MomentCheckState.NotRequired)
			{
				return $"{Ratio * 100.0:F1}%";
			}
			return "—";
		}
	}

	public string RatioPercentText => RatioText;

	public MomentCheckState State
	{
		[CompilerGenerated]
		get
		{
			return Al1xQxgCX1m;
		}
		[CompilerGenerated]
		set
		{
			Al1xQxgCX1m = value;
		}
	}

	public string StateText => State switch
	{
		MomentCheckState.Review => "XEM XÉT", 
		MomentCheckState.Pass => "ĐẠT", 
		MomentCheckState.Fail => "KHÔNG ĐẠT", 
		_ => "THÔNG TIN", 
	};

	public string StatusText => StateText;

	public string GovCombo
	{
		[CompilerGenerated]
		get
		{
			return JsNxQmL44rZ;
		}
		[CompilerGenerated]
		set
		{
			JsNxQmL44rZ = value;
		}
	}

	public string ComboName => GovCombo;

	internal static bool v2DqpG6xDJQtTnrYlrQ9()
	{
		return jGuufK6xJLeurdZhEmaZ == null;
	}
}
