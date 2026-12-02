using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public class LoadCategoryDefinition
{
	[CompilerGenerated]
	private string ISbmp1uYFQu;

	[CompilerGenerated]
	private string HlImp7s4Nn9;

	[CompilerGenerated]
	private string eWPmpOKS3ps;

	private static object f2saZn66qLbwVNrWDYOR;

	public string Key
	{
		[CompilerGenerated]
		get
		{
			return ISbmp1uYFQu;
		}
		[CompilerGenerated]
		set
		{
			ISbmp1uYFQu = value;
		}
	}

	public string DisplayName
	{
		[CompilerGenerated]
		get
		{
			return HlImp7s4Nn9;
		}
		[CompilerGenerated]
		set
		{
			HlImp7s4Nn9 = value;
		}
	}

	public string Tooltip
	{
		[CompilerGenerated]
		get
		{
			return eWPmpOKS3ps;
		}
		[CompilerGenerated]
		set
		{
			eWPmpOKS3ps = value;
		}
	}

	public bool IsNone => Key == "NONE";

	public override string ToString()
	{
		return DisplayName;
	}

	internal static bool XQQN2w66gWILRjuWWrWO()
	{
		return f2saZn66qLbwVNrWDYOR == null;
	}
}
