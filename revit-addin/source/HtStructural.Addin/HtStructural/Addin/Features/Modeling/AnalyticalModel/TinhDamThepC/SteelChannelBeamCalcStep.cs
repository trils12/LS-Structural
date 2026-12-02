using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepC;

public sealed class SteelChannelBeamCalcStep
{
	[CompilerGenerated]
	private string ySexOj7V71g = string.Empty;

	[CompilerGenerated]
	private string fYhxONuMF1J = string.Empty;

	[CompilerGenerated]
	private string a39xOckVqV6 = string.Empty;

	[CompilerGenerated]
	private string C3SxOTFi0BT = string.Empty;

	[CompilerGenerated]
	private string cM3xO3xBYbA = string.Empty;

	[CompilerGenerated]
	private string Pp7xOZx4aOd = string.Empty;

	[CompilerGenerated]
	private SteelChannelBeamCheckState j5jxOPsBQFZ;

	[CompilerGenerated]
	private string awixORo57i6 = string.Empty;

	internal static object oap5B96cqET9Jm2d5O9f;

	public string Index
	{
		[CompilerGenerated]
		get
		{
			return ySexOj7V71g;
		}
		[CompilerGenerated]
		set
		{
			ySexOj7V71g = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return fYhxONuMF1J;
		}
		[CompilerGenerated]
		set
		{
			fYhxONuMF1J = value;
		}
	}

	public string Clause
	{
		[CompilerGenerated]
		get
		{
			return a39xOckVqV6;
		}
		[CompilerGenerated]
		set
		{
			a39xOckVqV6 = value;
		}
	}

	public string Formula
	{
		[CompilerGenerated]
		get
		{
			return C3SxOTFi0BT;
		}
		[CompilerGenerated]
		set
		{
			C3SxOTFi0BT = value;
		}
	}

	public string Substitution
	{
		[CompilerGenerated]
		get
		{
			return cM3xO3xBYbA;
		}
		[CompilerGenerated]
		set
		{
			cM3xO3xBYbA = value;
		}
	}

	public string Evaluation
	{
		[CompilerGenerated]
		get
		{
			return Pp7xOZx4aOd;
		}
		[CompilerGenerated]
		set
		{
			Pp7xOZx4aOd = value;
		}
	}

	public SteelChannelBeamCheckState State
	{
		[CompilerGenerated]
		get
		{
			return j5jxOPsBQFZ;
		}
		[CompilerGenerated]
		set
		{
			j5jxOPsBQFZ = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return awixORo57i6;
		}
		[CompilerGenerated]
		set
		{
			awixORo57i6 = value;
		}
	}

	public string StateBadgeText => State switch
	{
		SteelChannelBeamCheckState.NotRequired => "MIỄN KIỂM TRA", 
		SteelChannelBeamCheckState.Pass => "ĐẠT", 
		SteelChannelBeamCheckState.Fail => "KHÔNG ĐẠT", 
		SteelChannelBeamCheckState.Review => "CẦN XEM XÉT", 
		_ => "CHƯA KIỂM TRA", 
	};

	internal static bool FnY67C6cguPJBdM9PpvN()
	{
		return oap5B96cqET9Jm2d5O9f == null;
	}
}
