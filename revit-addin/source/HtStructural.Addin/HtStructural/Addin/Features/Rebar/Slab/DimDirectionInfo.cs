using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Rebar.Slab;

public struct DimDirectionInfo
{
	[CompilerGenerated]
	private DimDirection eGInPJqbWFS;

	[CompilerGenerated]
	private XYZ inHnPDPccoN;

	[CompilerGenerated]
	private int N5wnPb1KQrx;

	[CompilerGenerated]
	private XYZ OganPvGAkCx;

	[CompilerGenerated]
	private int hlynPBlaL6U;

	[CompilerGenerated]
	private DimDirection Bj9nPGsL0nN;

	[CompilerGenerated]
	private DimDirection kWbnPhMWbAs;

	[CompilerGenerated]
	private int UWhnPwDLSWY;

	[CompilerGenerated]
	private XYZ lYSnPQKUGlc;

	[CompilerGenerated]
	private DimDirection PVEnP6qAAGo;

	[CompilerGenerated]
	private int BjanPrHt7Vw;

	[CompilerGenerated]
	private XYZ jHgnPXo3U35;

	internal static object Nqxoidh4ByJsg1bYGes3;

	public DimDirection DimensDir
	{
		[CompilerGenerated]
		readonly get
		{
			return eGInPJqbWFS;
		}
		[CompilerGenerated]
		set
		{
			eGInPJqbWFS = value;
		}
	}

	public XYZ Direction
	{
		[CompilerGenerated]
		readonly get
		{
			return inHnPDPccoN;
		}
		[CompilerGenerated]
		set
		{
			inHnPDPccoN = value;
		}
	}

	public int DirectionDigit
	{
		[CompilerGenerated]
		readonly get
		{
			return N5wnPb1KQrx;
		}
		[CompilerGenerated]
		set
		{
			N5wnPb1KQrx = value;
		}
	}

	public XYZ ViewDir
	{
		[CompilerGenerated]
		readonly get
		{
			return OganPvGAkCx;
		}
		[CompilerGenerated]
		set
		{
			OganPvGAkCx = value;
		}
	}

	public int ViewDirDigit
	{
		[CompilerGenerated]
		readonly get
		{
			return hlynPBlaL6U;
		}
		[CompilerGenerated]
		set
		{
			hlynPBlaL6U = value;
		}
	}

	public DimDirection ViewDirDir
	{
		[CompilerGenerated]
		readonly get
		{
			return Bj9nPGsL0nN;
		}
		[CompilerGenerated]
		set
		{
			Bj9nPGsL0nN = value;
		}
	}

	public DimDirection ViewRight
	{
		[CompilerGenerated]
		readonly get
		{
			return kWbnPhMWbAs;
		}
		[CompilerGenerated]
		set
		{
			kWbnPhMWbAs = value;
		}
	}

	public int ViewRightDigit
	{
		[CompilerGenerated]
		readonly get
		{
			return UWhnPwDLSWY;
		}
		[CompilerGenerated]
		set
		{
			UWhnPwDLSWY = value;
		}
	}

	public XYZ ViewRightDirection
	{
		[CompilerGenerated]
		readonly get
		{
			return lYSnPQKUGlc;
		}
		[CompilerGenerated]
		set
		{
			lYSnPQKUGlc = value;
		}
	}

	public DimDirection ViewUp
	{
		[CompilerGenerated]
		readonly get
		{
			return PVEnP6qAAGo;
		}
		[CompilerGenerated]
		set
		{
			PVEnP6qAAGo = value;
		}
	}

	public int ViewUpDigit
	{
		[CompilerGenerated]
		readonly get
		{
			return BjanPrHt7Vw;
		}
		[CompilerGenerated]
		set
		{
			BjanPrHt7Vw = value;
		}
	}

	public XYZ ViewUpDirection
	{
		[CompilerGenerated]
		readonly get
		{
			return jHgnPXo3U35;
		}
		[CompilerGenerated]
		set
		{
			jHgnPXo3U35 = value;
		}
	}

	public DimDirectionInfo(View view_0, XYZ xyz_4)
	{
		this = default;
		Direction = xyz_4;
		DirectionDigit = ((!SlabGeometryHelper.r17nFJqEbwi(Direction)) ? 1 : (-1));
		ViewDir = view_0.ViewDirection;
		ViewDirDigit = ((!SlabGeometryHelper.r17nFJqEbwi(ViewDir)) ? 1 : (-1));
		ViewUpDirection = view_0.UpDirection;
		ViewRightDirection = view_0.RightDirection;
		ViewUpDigit = ((!SlabGeometryHelper.r17nFJqEbwi(ViewUpDirection)) ? 1 : (-1));
		ViewRightDigit = ((!SlabGeometryHelper.r17nFJqEbwi(ViewRightDirection)) ? 1 : (-1));
		ViewUp = SlabGeometryHelper.shZnFRm6tHB(ViewUpDirection);
		ViewRight = SlabGeometryHelper.shZnFRm6tHB(ViewRightDirection);
		DimensDir = SlabGeometryHelper.shZnFRm6tHB(xyz_4);
		ViewDirDir = SlabGeometryHelper.shZnFRm6tHB(ViewDir);
	}

	internal static bool FR5BU7h4GkPxbKajmWqw()
	{
		return Nqxoidh4ByJsg1bYGes3 == null;
	}
}
