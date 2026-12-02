using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal readonly struct FrameBounds2(double double_4, double double_5, double double_6, double double_7)
{
	[CompilerGenerated]
	private readonly double mQBMukkRdPh = double_4;

	[CompilerGenerated]
	private readonly double eWpMuALVVMq = double_5;

	[CompilerGenerated]
	private readonly double BXrMuFi46gG = double_6;

	[CompilerGenerated]
	private readonly double iZTMuYeLNg5 = double_7;

	private static object W5TZEEQqAn9hB0E6iNTW;

	public double MinX
	{
		[CompilerGenerated]
		get
		{
			return mQBMukkRdPh;
		}
	}

	public double MinY
	{
		[CompilerGenerated]
		get
		{
			return eWpMuALVVMq;
		}
	}

	public double MaxX
	{
		[CompilerGenerated]
		get
		{
			return BXrMuFi46gG;
		}
	}

	public double MaxY
	{
		[CompilerGenerated]
		get
		{
			return iZTMuYeLNg5;
		}
	}

	public double Width => MaxX - MinX;

	public double Height => MaxY - MinY;

	public static FrameBounds2 PAjMuoXpMF2(IEnumerable<FramePoint2> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			List<FramePoint2> list = ienumerable_0.ToList();
			if (list.Count == 0)
			{
				throw new ArgumentException("Khong co diem de tinh bounds.", "points");
			}
			return new FrameBounds2(list.Min((FramePoint2 item) => item.X), list.Min((FramePoint2 item) => item.Y), list.Max((FramePoint2 item) => item.X), list.Max((FramePoint2 item) => item.Y));
		}
		throw new ArgumentNullException("points");
	}

	internal static bool blPWEPQqF1fXcds8J350()
	{
		return W5TZEEQqAn9hB0E6iNTW == null;
	}
}
