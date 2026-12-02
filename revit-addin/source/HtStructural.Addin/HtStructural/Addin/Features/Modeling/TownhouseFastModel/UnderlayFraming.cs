using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayFraming
{
	[CompilerGenerated]
	private readonly DraftPoint mCalzKr7fhb;

	[CompilerGenerated]
	private readonly DraftPoint oqglzED7Qlg;

	[CompilerGenerated]
	private readonly bool N7Ulz4q6niJ;

	[CompilerGenerated]
	private readonly DraftPoint? AIalzo8Qm3G;

	[CompilerGenerated]
	private readonly double lOPlzkLmPnR;

	[CompilerGenerated]
	private readonly double xCwlzAaIDpB;

	[CompilerGenerated]
	private readonly string ItElzFFpnGJ;

	[CompilerGenerated]
	private readonly string CeHlzY3HXRp;

	[CompilerGenerated]
	private readonly double eBElzdWIjEA;

	private static object gvejH2QyimtIZo9ChM3n;

	public DraftPoint Start
	{
		[CompilerGenerated]
		get
		{
			return mCalzKr7fhb;
		}
	}

	public DraftPoint End
	{
		[CompilerGenerated]
		get
		{
			return oqglzED7Qlg;
		}
	}

	public bool IsArc
	{
		[CompilerGenerated]
		get
		{
			return N7Ulz4q6niJ;
		}
	}

	public DraftPoint? ArcMidPoint
	{
		[CompilerGenerated]
		get
		{
			return AIalzo8Qm3G;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return lOPlzkLmPnR;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return xCwlzAaIDpB;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return ItElzFFpnGJ;
		}
	}

	public string FramingTypeName
	{
		[CompilerGenerated]
		get
		{
			return CeHlzY3HXRp;
		}
	}

	public double ZOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return eBElzdWIjEA;
		}
	}

	public DraftSegment CenterLine => new DraftSegment(Start, End);

	public UnderlayFraming(DraftPoint draftPoint_2, DraftPoint draftPoint_3, bool bool_1, DraftPoint? nullable_1, double double_3, double double_4, string string_2, string string_3, double double_5 = 0.0)
	{
		mCalzKr7fhb = draftPoint_2;
		oqglzED7Qlg = draftPoint_3;
		N7Ulz4q6niJ = bool_1;
		AIalzo8Qm3G = nullable_1;
		lOPlzkLmPnR = double_3;
		xCwlzAaIDpB = double_4;
		ItElzFFpnGJ = string_2;
		CeHlzY3HXRp = string_3;
		eBElzdWIjEA = double_5;
	}

	internal static bool CIgWt1QyerlbaeoLyD96()
	{
		return gvejH2QyimtIZo9ChM3n == null;
	}
}
