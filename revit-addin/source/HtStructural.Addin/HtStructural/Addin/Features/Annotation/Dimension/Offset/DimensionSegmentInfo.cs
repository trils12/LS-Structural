using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Annotation.Dimension.Offset;

public class DimensionSegmentInfo
{
	[CompilerGenerated]
	private readonly DimensionSegment v7rnZOxgwFj;

	[CompilerGenerated]
	private readonly double rQWnZquxKBr;

	[CompilerGenerated]
	private readonly DimensionSegment YrbnZgNBoOf;

	[CompilerGenerated]
	private readonly DimensionSegment lWWnZadmhPM;

	[CompilerGenerated]
	private bool wrpnZKpZHrB;

	[CompilerGenerated]
	private double m2dnZE87MNW;

	private readonly string W8fnZ4lHlec;

	internal static object eZ0y5Ih4jGqNiy73HvVa;

	public DimensionSegment Segment
	{
		[CompilerGenerated]
		get
		{
			return v7rnZOxgwFj;
		}
	}

	public double Value
	{
		[CompilerGenerated]
		get
		{
			return rQWnZquxKBr;
		}
	}

	public DimensionSegment AfterSegment
	{
		[CompilerGenerated]
		get
		{
			return YrbnZgNBoOf;
		}
	}

	public DimensionSegment BeforeSegment
	{
		[CompilerGenerated]
		get
		{
			return lWWnZadmhPM;
		}
	}

	public bool IsFirst => BeforeSegment == null;

	public bool IsLast => AfterSegment == null;

	public bool IsMiddle
	{
		get
		{
			if (!IsFirst)
			{
				return !IsLast;
			}
			return false;
		}
	}

	public bool NeedCorrect
	{
		[CompilerGenerated]
		get
		{
			return wrpnZKpZHrB;
		}
		[CompilerGenerated]
		set
		{
			wrpnZKpZHrB = value;
		}
	}

	public double StringLength
	{
		[CompilerGenerated]
		get
		{
			return m2dnZE87MNW;
		}
		[CompilerGenerated]
		set
		{
			m2dnZE87MNW = value;
		}
	}

	public string ValueString => W8fnZ4lHlec;

	public DimensionSegmentInfo(DimensionSegment dimensionSegment_3, DimensionSegment dimensionSegment_4, DimensionSegment dimensionSegment_5)
	{
		v7rnZOxgwFj = dimensionSegment_3;
		lWWnZadmhPM = dimensionSegment_4;
		YrbnZgNBoOf = dimensionSegment_5;
		if (Segment.Value.HasValue)
		{
			rQWnZquxKBr = Segment.Value.Value;
			W8fnZ4lHlec = Segment.ValueString;
		}
	}

	public void CX8nZ7Tm8dJ(double double_2, double double_3, double double_4)
	{
		if (!Segment.IsTextPositionAdjustable())
		{
			NeedCorrect = false;
			return;
		}
		StringLength = (double)W8fnZ4lHlec.Length * double_3 * double_2 * double_4;
		NeedCorrect = StringLength >= Value;
	}

	internal static bool ytWMNHh4NeOdDuReXJqg()
	{
		return eZ0y5Ih4jGqNiy73HvVa == null;
	}
}
