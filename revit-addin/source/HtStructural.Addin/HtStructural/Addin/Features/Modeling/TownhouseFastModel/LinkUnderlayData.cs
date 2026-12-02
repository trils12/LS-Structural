using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class LinkUnderlayData
{
	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayOutline> HClMVU6NDN1;

	[CompilerGenerated]
	private readonly string utCMVLcEylW;

	[CompilerGenerated]
	private readonly double UE6MVCcU5oQ;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayWall> oI6MViihavm;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayDoor> fuFMVeNeqXQ;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayWindow> jICMVlVQWEr;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayColumn> H33MVMu1xAE;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayStair> Ov3MV9UGp9S;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayFloor> xOSMVxV6DZo;

	[CompilerGenerated]
	private readonly IReadOnlyList<UnderlayFraming> QoCMVmdJQ8i;

	private static object oFER3RQycmW8P7k73avF;

	public IReadOnlyList<UnderlayOutline> Outlines
	{
		[CompilerGenerated]
		get
		{
			return HClMVU6NDN1;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return utCMVLcEylW;
		}
	}

	public double ElevationMm
	{
		[CompilerGenerated]
		get
		{
			return UE6MVCcU5oQ;
		}
	}

	public IReadOnlyList<UnderlayWall> Walls
	{
		[CompilerGenerated]
		get
		{
			return oI6MViihavm;
		}
	}

	public IReadOnlyList<UnderlayDoor> Doors
	{
		[CompilerGenerated]
		get
		{
			return fuFMVeNeqXQ;
		}
	}

	public IReadOnlyList<UnderlayWindow> Windows
	{
		[CompilerGenerated]
		get
		{
			return jICMVlVQWEr;
		}
	}

	public IReadOnlyList<UnderlayColumn> Columns
	{
		[CompilerGenerated]
		get
		{
			return H33MVMu1xAE;
		}
	}

	public IReadOnlyList<UnderlayStair> Stairs
	{
		[CompilerGenerated]
		get
		{
			return Ov3MV9UGp9S;
		}
	}

	public IReadOnlyList<UnderlayFloor> Floors
	{
		[CompilerGenerated]
		get
		{
			return xOSMVxV6DZo;
		}
	}

	public IReadOnlyList<UnderlayFraming> Framings
	{
		[CompilerGenerated]
		get
		{
			return QoCMVmdJQ8i;
		}
	}

	public bool HasContent
	{
		get
		{
			if (Walls.Count > 0 || Doors.Count > 0 || Windows.Count > 0 || Columns.Count > 0 || Stairs.Count > 0 || Floors.Count > 0 || Framings.Count > 0)
			{
				return true;
			}
			return Outlines.Count > 0;
		}
	}

	public int TotalCount => Walls.Count + Doors.Count + Windows.Count + Columns.Count + Stairs.Count + Floors.Count + Framings.Count + Outlines.Count;

	public LinkUnderlayData(string string_1, double double_1, IReadOnlyList<UnderlayWall> ireadOnlyList_8, IReadOnlyList<UnderlayDoor> ireadOnlyList_9, IReadOnlyList<UnderlayWindow> ireadOnlyList_10, IReadOnlyList<UnderlayColumn> ireadOnlyList_11, IReadOnlyList<UnderlayStair> ireadOnlyList_12, IReadOnlyList<UnderlayOutline>? outlines = null, IReadOnlyList<UnderlayFloor>? floors = null, IReadOnlyList<UnderlayFraming>? framings = null)
	{
		utCMVLcEylW = string_1;
		UE6MVCcU5oQ = double_1;
		oI6MViihavm = ireadOnlyList_8;
		fuFMVeNeqXQ = ireadOnlyList_9;
		jICMVlVQWEr = ireadOnlyList_10;
		H33MVMu1xAE = ireadOnlyList_11;
		Ov3MV9UGp9S = ireadOnlyList_12;
		HClMVU6NDN1 = outlines ?? new List<UnderlayOutline>();
		xOSMVxV6DZo = floors ?? new List<UnderlayFloor>();
		QoCMVmdJQ8i = framings ?? new List<UnderlayFraming>();
	}

	internal static bool jqdpixQyTFJViUQ9AXhx()
	{
		return oFER3RQycmW8P7k73avF == null;
	}
}
