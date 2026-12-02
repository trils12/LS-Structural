using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

public class CadToRevitPayload
{
	[CompilerGenerated]
	private CadToRevitMode Bebch8xxaSv;

	[CompilerGenerated]
	private List<double[]> Wh5ch5quaws = new List<double[]>();

	[CompilerGenerated]
	private List<CadGridLineData> jHlchu2v1DC = new List<CadGridLineData>();

	[CompilerGenerated]
	private List<CadPileData> qxuch1KbTnw = new List<CadPileData>();

	[CompilerGenerated]
	private FamilySymbol cVnch7Q44Wu;

	[CompilerGenerated]
	private FamilySymbol ebUchOQlnYY;

	[CompilerGenerated]
	private ElementId vxechqH7VYp;

	[CompilerGenerated]
	private ElementId vbcchgHQpeg;

	[CompilerGenerated]
	private string TR7cha0uYCk;

	[CompilerGenerated]
	private double DAuchKQtRQt;

	[CompilerGenerated]
	private double Ax0chEZ5yvi;

	[CompilerGenerated]
	private FamilySymbol nHbch4YrabQ;

	[CompilerGenerated]
	private WallType muLchoFx60o;

	[CompilerGenerated]
	private ElementId Tgtchk9L1TI;

	[CompilerGenerated]
	private string WGRchAcHerp;

	[CompilerGenerated]
	private FloorType s5FchFv3GZV;

	internal static object wv8a5xrVRHHKGOYDPKXm;

	public CadToRevitMode Mode
	{
		[CompilerGenerated]
		get
		{
			return Bebch8xxaSv;
		}
		[CompilerGenerated]
		set
		{
			Bebch8xxaSv = value;
		}
	}

	public List<double[]> Points
	{
		[CompilerGenerated]
		get
		{
			return Wh5ch5quaws;
		}
		[CompilerGenerated]
		set
		{
			Wh5ch5quaws = value;
		}
	}

	public List<CadGridLineData> Grids
	{
		[CompilerGenerated]
		get
		{
			return jHlchu2v1DC;
		}
		[CompilerGenerated]
		set
		{
			jHlchu2v1DC = value;
		}
	}

	public List<CadPileData> Piles
	{
		[CompilerGenerated]
		get
		{
			return qxuch1KbTnw;
		}
		[CompilerGenerated]
		set
		{
			qxuch1KbTnw = value;
		}
	}

	public FamilySymbol PileType
	{
		[CompilerGenerated]
		get
		{
			return cVnch7Q44Wu;
		}
		[CompilerGenerated]
		set
		{
			cVnch7Q44Wu = value;
		}
	}

	public FamilySymbol ColumnType
	{
		[CompilerGenerated]
		get
		{
			return ebUchOQlnYY;
		}
		[CompilerGenerated]
		set
		{
			ebUchOQlnYY = value;
		}
	}

	public ElementId LevelBotId
	{
		[CompilerGenerated]
		get
		{
			return vxechqH7VYp;
		}
		[CompilerGenerated]
		set
		{
			vxechqH7VYp = value;
		}
	}

	public ElementId LevelTopId
	{
		[CompilerGenerated]
		get
		{
			return vbcchgHQpeg;
		}
		[CompilerGenerated]
		set
		{
			vbcchgHQpeg = value;
		}
	}

	public string NewBeamSize
	{
		[CompilerGenerated]
		get
		{
			return TR7cha0uYCk;
		}
		[CompilerGenerated]
		set
		{
			TR7cha0uYCk = value;
		}
	}

	public double NewBeamWidth
	{
		[CompilerGenerated]
		get
		{
			return DAuchKQtRQt;
		}
		[CompilerGenerated]
		set
		{
			DAuchKQtRQt = value;
		}
	}

	public double NewBeamHeight
	{
		[CompilerGenerated]
		get
		{
			return Ax0chEZ5yvi;
		}
		[CompilerGenerated]
		set
		{
			Ax0chEZ5yvi = value;
		}
	}

	public FamilySymbol BeamType
	{
		[CompilerGenerated]
		get
		{
			return nHbch4YrabQ;
		}
		[CompilerGenerated]
		set
		{
			nHbch4YrabQ = value;
		}
	}

	public WallType WallType
	{
		[CompilerGenerated]
		get
		{
			return muLchoFx60o;
		}
		[CompilerGenerated]
		set
		{
			muLchoFx60o = value;
		}
	}

	public ElementId LevelId
	{
		[CompilerGenerated]
		get
		{
			return Tgtchk9L1TI;
		}
		[CompilerGenerated]
		set
		{
			Tgtchk9L1TI = value;
		}
	}

	public string JustificationInput
	{
		[CompilerGenerated]
		get
		{
			return WGRchAcHerp;
		}
		[CompilerGenerated]
		set
		{
			WGRchAcHerp = value;
		}
	}

	public FloorType FloorType
	{
		[CompilerGenerated]
		get
		{
			return s5FchFv3GZV;
		}
		[CompilerGenerated]
		set
		{
			s5FchFv3GZV = value;
		}
	}

	internal static bool prN2fYrVJm8iKfgmLOXo()
	{
		return wv8a5xrVRHHKGOYDPKXm == null;
	}
}
