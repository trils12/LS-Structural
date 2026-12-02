using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayFloor
{
	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> p2Wlz5P0M0f;

	[CompilerGenerated]
	private readonly IReadOnlyList<IReadOnlyList<DraftPoint>> s5Klzuc1mPr;

	[CompilerGenerated]
	private readonly double kaJlz1KX8rb;

	[CompilerGenerated]
	private readonly string WrMlz7LWVYo;

	[CompilerGenerated]
	private readonly string wHmlzOxrOcM;

	[CompilerGenerated]
	private readonly double Wr9lzqUsiEP;

	public IReadOnlyList<DraftPoint> OuterBoundary
	{
		[CompilerGenerated]
		get
		{
			return p2Wlz5P0M0f;
		}
	}

	public IReadOnlyList<IReadOnlyList<DraftPoint>> OpeningBoundaries
	{
		[CompilerGenerated]
		get
		{
			return s5Klzuc1mPr;
		}
	}

	public double ElevationOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return kaJlz1KX8rb;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return WrMlz7LWVYo;
		}
	}

	public string FloorTypeName
	{
		[CompilerGenerated]
		get
		{
			return wHmlzOxrOcM;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return Wr9lzqUsiEP;
		}
	}

	public UnderlayFloor(IReadOnlyList<DraftPoint> ireadOnlyList_2, IReadOnlyList<IReadOnlyList<DraftPoint>> ireadOnlyList_3, double double_2, string string_1, string string_2, double double_3 = 100.0)
	{
		p2Wlz5P0M0f = ireadOnlyList_2;
		s5Klzuc1mPr = ireadOnlyList_3 ?? Array.Empty<IReadOnlyList<DraftPoint>>();
		kaJlz1KX8rb = double_2;
		WrMlz7LWVYo = string_1;
		wHmlzOxrOcM = string_2;
		Wr9lzqUsiEP = ((double_3 <= 0.0) ? 100.0 : double_3);
	}
}
