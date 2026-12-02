using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalModelManager;

public class AnalyticalModelError
{
	[CompilerGenerated]
	private AnalyticalErrorType FJL9mLkN8o1;

	[CompilerGenerated]
	private string N6i9mCYnxre;

	[CompilerGenerated]
	private List<int> Jid9miDu3Pf = new List<int>();

	[CompilerGenerated]
	private double fNn9meHs5dQ;

	[CompilerGenerated]
	private double hyQ9ml2M9Ge;

	[CompilerGenerated]
	private double lcs9mMf5N0X;

	[CompilerGenerated]
	private double ncQ9m9Uum0e;

	internal static object N71b13QYejd4YHh5E0mv;

	public AnalyticalErrorType ErrorType
	{
		[CompilerGenerated]
		get
		{
			return FJL9mLkN8o1;
		}
		[CompilerGenerated]
		set
		{
			FJL9mLkN8o1 = value;
		}
	}

	public string ErrorTypeDisplay => ErrorType switch
	{
		AnalyticalErrorType.SlabCornerDeviation => "Lệch Góc Sàn", 
		AnalyticalErrorType.DuplicateBeam => "Trùng Dầm", 
		AnalyticalErrorType.DuplicateColumn => "Trùng Cột", 
		AnalyticalErrorType.DuplicateSlab => "Trùng Sàn", 
		AnalyticalErrorType.NodeDisconnection => "Lệch Nút", 
		_ => "Lỗi Khác", 
	};

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return N6i9mCYnxre;
		}
		[CompilerGenerated]
		set
		{
			N6i9mCYnxre = value;
		}
	}

	public List<int> RelatedRevitIds
	{
		[CompilerGenerated]
		get
		{
			return Jid9miDu3Pf;
		}
		[CompilerGenerated]
		set
		{
			Jid9miDu3Pf = value;
		}
	}

	public double DeviationMm
	{
		[CompilerGenerated]
		get
		{
			return fNn9meHs5dQ;
		}
		[CompilerGenerated]
		set
		{
			fNn9meHs5dQ = value;
		}
	}

	public double ErrorX
	{
		[CompilerGenerated]
		get
		{
			return hyQ9ml2M9Ge;
		}
		[CompilerGenerated]
		set
		{
			hyQ9ml2M9Ge = value;
		}
	}

	public double ErrorY
	{
		[CompilerGenerated]
		get
		{
			return lcs9mMf5N0X;
		}
		[CompilerGenerated]
		set
		{
			lcs9mMf5N0X = value;
		}
	}

	public double ErrorZ
	{
		[CompilerGenerated]
		get
		{
			return ncQ9m9Uum0e;
		}
		[CompilerGenerated]
		set
		{
			ncQ9m9Uum0e = value;
		}
	}

	internal static bool T8R2QIQYlXIMCU4HKK6v()
	{
		return N71b13QYejd4YHh5E0mv == null;
	}
}
