using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public class DrawingSheetPage
{
	[CompilerGenerated]
	private int IldT35i8vb5;

	[CompilerGenerated]
	private readonly DrawingScene YoZT3ux7pZN = new DrawingScene();

	[CompilerGenerated]
	private double gFET31CdkB9;

	[CompilerGenerated]
	private double GvjT374hAhn;

	[CompilerGenerated]
	private double HOeT3O7cYVk = 10.0;

	[CompilerGenerated]
	private readonly List<string> AMdT3qRnYLt = new List<string>();

	[CompilerGenerated]
	private readonly List<SheetAnnotationLayer> soJT3ggbPoe = new List<SheetAnnotationLayer>();

	[CompilerGenerated]
	private readonly List<SheetViewPlacement> Fd5T3aJMcre = new List<SheetViewPlacement>();

	[CompilerGenerated]
	private readonly List<PartHitRegion> z9vT3KqadO6 = new List<PartHitRegion>();

	[CompilerGenerated]
	private int M8HT3E68I6N;

	[CompilerGenerated]
	private int MuVT34DoeVe;

	[CompilerGenerated]
	private int g3qT3ox1Q3w;

	[CompilerGenerated]
	private int CUaT3kWCA1c;

	[CompilerGenerated]
	private int xrIT3Av6mQl;

	[CompilerGenerated]
	private int WGxT3FMdPdl;

	internal static object jJUZB4rMdEpB7gEd3ef1;

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return IldT35i8vb5;
		}
		[CompilerGenerated]
		set
		{
			IldT35i8vb5 = value;
		}
	}

	public DrawingScene Scene
	{
		[CompilerGenerated]
		get
		{
			return YoZT3ux7pZN;
		}
	}

	public double FrameWidth
	{
		[CompilerGenerated]
		get
		{
			return gFET31CdkB9;
		}
		[CompilerGenerated]
		set
		{
			gFET31CdkB9 = value;
		}
	}

	public double FrameHeight
	{
		[CompilerGenerated]
		get
		{
			return GvjT374hAhn;
		}
		[CompilerGenerated]
		set
		{
			GvjT374hAhn = value;
		}
	}

	public double FrameScale
	{
		[CompilerGenerated]
		get
		{
			return HOeT3O7cYVk;
		}
		[CompilerGenerated]
		set
		{
			HOeT3O7cYVk = value;
		}
	}

	public List<string> ViewNames
	{
		[CompilerGenerated]
		get
		{
			return AMdT3qRnYLt;
		}
	}

	public List<SheetAnnotationLayer> Annotations
	{
		[CompilerGenerated]
		get
		{
			return soJT3ggbPoe;
		}
	}

	public List<SheetViewPlacement> Placements
	{
		[CompilerGenerated]
		get
		{
			return Fd5T3aJMcre;
		}
	}

	public List<PartHitRegion> PartHits
	{
		[CompilerGenerated]
		get
		{
			return z9vT3KqadO6;
		}
	}

	public int ProtectedLineCount
	{
		[CompilerGenerated]
		get
		{
			return M8HT3E68I6N;
		}
		[CompilerGenerated]
		set
		{
			M8HT3E68I6N = value;
		}
	}

	public int ProtectedPolyCount
	{
		[CompilerGenerated]
		get
		{
			return MuVT34DoeVe;
		}
		[CompilerGenerated]
		set
		{
			MuVT34DoeVe = value;
		}
	}

	public int ProtectedCircleCount
	{
		[CompilerGenerated]
		get
		{
			return g3qT3ox1Q3w;
		}
		[CompilerGenerated]
		set
		{
			g3qT3ox1Q3w = value;
		}
	}

	public int ProtectedTextCount
	{
		[CompilerGenerated]
		get
		{
			return CUaT3kWCA1c;
		}
		[CompilerGenerated]
		set
		{
			CUaT3kWCA1c = value;
		}
	}

	public int ProtectedLeaderCount
	{
		[CompilerGenerated]
		get
		{
			return xrIT3Av6mQl;
		}
		[CompilerGenerated]
		set
		{
			xrIT3Av6mQl = value;
		}
	}

	public int ProtectedDimCount
	{
		[CompilerGenerated]
		get
		{
			return WGxT3FMdPdl;
		}
		[CompilerGenerated]
		set
		{
			WGxT3FMdPdl = value;
		}
	}

	public void wNsT38S6K5E()
	{
		ProtectedLineCount = Scene.Lines.Count;
		ProtectedPolyCount = Scene.Polys.Count;
		ProtectedCircleCount = Scene.Circles.Count;
		ProtectedTextCount = Scene.Texts.Count;
		ProtectedLeaderCount = Scene.Leaders.Count;
		ProtectedDimCount = Scene.Dims.Count;
	}

	internal static bool lYPBjCrMpLmL3K4pMwtV()
	{
		return jJUZB4rMdEpB7gEd3ef1 == null;
	}
}
