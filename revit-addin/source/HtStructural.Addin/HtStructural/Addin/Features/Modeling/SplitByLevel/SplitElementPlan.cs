using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.SplitByLevel;

public sealed class SplitElementPlan
{
	[CompilerGenerated]
	private ElementId QVClDfbGdwv = ElementId.InvalidElementId;

	[CompilerGenerated]
	private int WmBlDIyXgqq;

	[CompilerGenerated]
	private string pHXlDyiV8XU = string.Empty;

	[CompilerGenerated]
	private string RZFlDSZ0nOg = string.Empty;

	[CompilerGenerated]
	private string ljdlDWOUAAt = string.Empty;

	[CompilerGenerated]
	private string baGlD8BnS84 = string.Empty;

	[CompilerGenerated]
	private double zMUlD5jeV5Z;

	[CompilerGenerated]
	private double lwClDudpf59;

	[CompilerGenerated]
	private double fiulD14ng0Z;

	[CompilerGenerated]
	private double wESlD7AAipj;

	[CompilerGenerated]
	private readonly List<LevelSegment> omOlDOZS1yg = new List<LevelSegment>();

	[CompilerGenerated]
	private int grRlDqbJ7xB;

	[CompilerGenerated]
	private int B0qlDgPxMYH;

	[CompilerGenerated]
	private int XIxlDaHJuM8;

	[CompilerGenerated]
	private int Nn3lDKmaTbn;

	[CompilerGenerated]
	private readonly List<double> QtOlDEvQ0rv = new List<double>();

	[CompilerGenerated]
	private double r8clD4cKTAS;

	[CompilerGenerated]
	private int EH2lDorQBWO;

	[CompilerGenerated]
	private SplitSkipReason Ap1lDkNv5AX;

	[CompilerGenerated]
	private string AWwlDA7felS = string.Empty;

	private static object vxGJpTQwUtHTrr3JJLgH;

	public ElementId ElementId
	{
		[CompilerGenerated]
		get
		{
			return QVClDfbGdwv;
		}
		[CompilerGenerated]
		set
		{
			QVClDfbGdwv = value;
		}
	}

	public int ElementIdValue
	{
		[CompilerGenerated]
		get
		{
			return WmBlDIyXgqq;
		}
		[CompilerGenerated]
		set
		{
			WmBlDIyXgqq = value;
		}
	}

	public string Mark
	{
		[CompilerGenerated]
		get
		{
			return pHXlDyiV8XU;
		}
		[CompilerGenerated]
		set
		{
			pHXlDyiV8XU = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return RZFlDSZ0nOg;
		}
		[CompilerGenerated]
		set
		{
			RZFlDSZ0nOg = value;
		}
	}

	public string BaseLevelName
	{
		[CompilerGenerated]
		get
		{
			return ljdlDWOUAAt;
		}
		[CompilerGenerated]
		set
		{
			ljdlDWOUAAt = value;
		}
	}

	public string TopLevelName
	{
		[CompilerGenerated]
		get
		{
			return baGlD8BnS84;
		}
		[CompilerGenerated]
		set
		{
			baGlD8BnS84 = value;
		}
	}

	public double BaseOffset
	{
		[CompilerGenerated]
		get
		{
			return zMUlD5jeV5Z;
		}
		[CompilerGenerated]
		set
		{
			zMUlD5jeV5Z = value;
		}
	}

	public double TopOffset
	{
		[CompilerGenerated]
		get
		{
			return lwClDudpf59;
		}
		[CompilerGenerated]
		set
		{
			lwClDudpf59 = value;
		}
	}

	public double BaseElevation
	{
		[CompilerGenerated]
		get
		{
			return fiulD14ng0Z;
		}
		[CompilerGenerated]
		set
		{
			fiulD14ng0Z = value;
		}
	}

	public double TopElevation
	{
		[CompilerGenerated]
		get
		{
			return wESlD7AAipj;
		}
		[CompilerGenerated]
		set
		{
			wESlD7AAipj = value;
		}
	}

	public List<LevelSegment> Segments
	{
		[CompilerGenerated]
		get
		{
			return omOlDOZS1yg;
		}
	}

	public int SegmentCount => Segments.Count;

	public int RebarCount
	{
		[CompilerGenerated]
		get
		{
			return grRlDqbJ7xB;
		}
		[CompilerGenerated]
		set
		{
			grRlDqbJ7xB = value;
		}
	}

	public int TagCount
	{
		[CompilerGenerated]
		get
		{
			return B0qlDgPxMYH;
		}
		[CompilerGenerated]
		set
		{
			B0qlDgPxMYH = value;
		}
	}

	public int DimensionCount
	{
		[CompilerGenerated]
		get
		{
			return XIxlDaHJuM8;
		}
		[CompilerGenerated]
		set
		{
			XIxlDaHJuM8 = value;
		}
	}

	public int InsertCount
	{
		[CompilerGenerated]
		get
		{
			return Nn3lDKmaTbn;
		}
		[CompilerGenerated]
		set
		{
			Nn3lDKmaTbn = value;
		}
	}

	public List<double> CutElevations
	{
		[CompilerGenerated]
		get
		{
			return QtOlDEvQ0rv;
		}
	}

	public double CutOffset
	{
		[CompilerGenerated]
		get
		{
			return r8clD4cKTAS;
		}
		[CompilerGenerated]
		set
		{
			r8clD4cKTAS = value;
		}
	}

	public int MergedDuplicateLevels
	{
		[CompilerGenerated]
		get
		{
			return EH2lDorQBWO;
		}
		[CompilerGenerated]
		set
		{
			EH2lDorQBWO = value;
		}
	}

	public SplitSkipReason Skip
	{
		[CompilerGenerated]
		get
		{
			return Ap1lDkNv5AX;
		}
		[CompilerGenerated]
		set
		{
			Ap1lDkNv5AX = value;
		}
	}

	public string CorrelationKey
	{
		[CompilerGenerated]
		get
		{
			return AWwlDA7felS;
		}
		[CompilerGenerated]
		set
		{
			AWwlDA7felS = value;
		}
	}

	public bool CanSplit
	{
		get
		{
			if (Skip != SplitSkipReason.None)
			{
				return false;
			}
			return Segments.Count >= 2;
		}
	}

	internal static bool RuW4DGQwLh321CbZw0qB()
	{
		return vxGJpTQwUtHTrr3JJLgH == null;
	}
}
