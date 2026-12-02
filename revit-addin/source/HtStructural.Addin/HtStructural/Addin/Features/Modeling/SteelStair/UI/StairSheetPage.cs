using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public sealed class StairSheetPage
{
	[CompilerGenerated]
	private int LRXeuT2iutB;

	[CompilerGenerated]
	private int VIYeu3okFrR;

	[CompilerGenerated]
	private readonly DrawingScene laqeuZ2bbr0 = new DrawingScene();

	[CompilerGenerated]
	private int KjxeuPWe8PR = 50;

	[CompilerGenerated]
	private double ApFeuRqW72S;

	[CompilerGenerated]
	private double JNJeuJBHJlT;

	[CompilerGenerated]
	private readonly List<StairViewPlacement> CTmeuDRYjnE = new List<StairViewPlacement>();

	[CompilerGenerated]
	private string vZbeubIEP6C = string.Empty;

	internal static object gCN6LDQ3KcQgoLYMFmnL;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return LRXeuT2iutB;
		}
		[CompilerGenerated]
		set
		{
			LRXeuT2iutB = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return VIYeu3okFrR;
		}
		[CompilerGenerated]
		set
		{
			VIYeu3okFrR = value;
		}
	}

	public DrawingScene Scene
	{
		[CompilerGenerated]
		get
		{
			return laqeuZ2bbr0;
		}
	}

	public int FrameScale
	{
		[CompilerGenerated]
		get
		{
			return KjxeuPWe8PR;
		}
		[CompilerGenerated]
		set
		{
			KjxeuPWe8PR = value;
		}
	}

	public double PaperWidthMm
	{
		[CompilerGenerated]
		get
		{
			return ApFeuRqW72S;
		}
		[CompilerGenerated]
		set
		{
			ApFeuRqW72S = value;
		}
	}

	public double PaperHeightMm
	{
		[CompilerGenerated]
		get
		{
			return JNJeuJBHJlT;
		}
		[CompilerGenerated]
		set
		{
			JNJeuJBHJlT = value;
		}
	}

	public double FrameWidth => PaperWidthMm * (double)FrameScale;

	public double FrameHeight => PaperHeightMm * (double)FrameScale;

	public List<StairViewPlacement> Placements
	{
		[CompilerGenerated]
		get
		{
			return CTmeuDRYjnE;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return vZbeubIEP6C;
		}
		[CompilerGenerated]
		set
		{
			vZbeubIEP6C = value;
		}
	}

	internal static bool HMCG4WQ3EWmWtySmFWRN()
	{
		return gCN6LDQ3KcQgoLYMFmnL == null;
	}
}
