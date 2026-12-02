using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

public sealed class ReviewSheetItem
{
	[CompilerGenerated]
	private string lSgL3m7CoPH;

	[CompilerGenerated]
	private string AubL3jm9mOL;

	[CompilerGenerated]
	private string FoyL3NrhKiK;

	internal static object RJ7PpLwIaRabpERoxZy7;

	public string UniqueId
	{
		[CompilerGenerated]
		get
		{
			return lSgL3m7CoPH;
		}
		[CompilerGenerated]
		set
		{
			lSgL3m7CoPH = value;
		}
	}

	public string SheetNumber
	{
		[CompilerGenerated]
		get
		{
			return AubL3jm9mOL;
		}
		[CompilerGenerated]
		set
		{
			AubL3jm9mOL = value;
		}
	}

	public string SheetName
	{
		[CompilerGenerated]
		get
		{
			return FoyL3NrhKiK;
		}
		[CompilerGenerated]
		set
		{
			FoyL3NrhKiK = value;
		}
	}

	public string DisplayName => SheetNumber + " — " + SheetName;

	internal static bool HJtgWpwIKPDYpHesxXWf()
	{
		return RJ7PpLwIaRabpERoxZy7 == null;
	}
}
