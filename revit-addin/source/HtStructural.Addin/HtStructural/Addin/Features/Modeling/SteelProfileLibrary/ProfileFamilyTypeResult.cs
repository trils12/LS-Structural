using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary;

public sealed class ProfileFamilyTypeResult
{
	[CompilerGenerated]
	private string KS9lnN4aHqx = string.Empty;

	[CompilerGenerated]
	private string PL1lncc9hSb = string.Empty;

	[CompilerGenerated]
	private string P95lnTWoYLO = string.Empty;

	[CompilerGenerated]
	private string fevln3CXXiU = string.Empty;

	[CompilerGenerated]
	private string B6UlnZG0Zpf = string.Empty;

	[CompilerGenerated]
	private bool lwrlnPBwwPG;

	[CompilerGenerated]
	private List<string> Fa3lnRmAD80 = new List<string>();

	internal static object uM7UO6QbrSbehB8PkIZr;

	public string Target
	{
		[CompilerGenerated]
		get
		{
			return KS9lnN4aHqx;
		}
		[CompilerGenerated]
		set
		{
			KS9lnN4aHqx = value;
		}
	}

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return PL1lncc9hSb;
		}
		[CompilerGenerated]
		set
		{
			PL1lncc9hSb = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return P95lnTWoYLO;
		}
		[CompilerGenerated]
		set
		{
			P95lnTWoYLO = value;
		}
	}

	public string SymbolUniqueId
	{
		[CompilerGenerated]
		get
		{
			return fevln3CXXiU;
		}
		[CompilerGenerated]
		set
		{
			fevln3CXXiU = value;
		}
	}

	public string SourcePath
	{
		[CompilerGenerated]
		get
		{
			return B6UlnZG0Zpf;
		}
		[CompilerGenerated]
		set
		{
			B6UlnZG0Zpf = value;
		}
	}

	public bool WasCreated
	{
		[CompilerGenerated]
		get
		{
			return lwrlnPBwwPG;
		}
		[CompilerGenerated]
		set
		{
			lwrlnPBwwPG = value;
		}
	}

	public List<string> AppliedParameters
	{
		[CompilerGenerated]
		get
		{
			return Fa3lnRmAD80;
		}
		[CompilerGenerated]
		set
		{
			Fa3lnRmAD80 = value;
		}
	}

	public string DisplayText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(FamilyName))
			{
				return Target + ": " + FamilyName + " : " + TypeName;
			}
			return Target;
		}
	}

	internal static bool UGD1ItQbXXp5Pw0WIUNv()
	{
		return uM7UO6QbrSbehB8PkIZr == null;
	}
}
