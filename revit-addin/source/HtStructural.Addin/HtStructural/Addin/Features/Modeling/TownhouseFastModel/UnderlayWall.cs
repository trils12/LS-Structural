using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayWall
{
	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> QYiltzkGxNQ;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> RNelzV8hIF7;

	[CompilerGenerated]
	private readonly DraftSegment AwklzneQJ6p;

	[CompilerGenerated]
	private readonly double MUClzs1TnHx;

	[CompilerGenerated]
	private readonly double LurlzHsGVnO;

	[CompilerGenerated]
	private readonly DraftSegment VpmlzU7If2G;

	[CompilerGenerated]
	private readonly DraftSegment? Y1YlzLBBWoZ;

	[CompilerGenerated]
	private readonly DraftSegment? hk5lzCJHBe7;

	[CompilerGenerated]
	private readonly string YxSlziT2TFN;

	[CompilerGenerated]
	private readonly string m2elze6NWxu;

	private static object JZ3bejQIEorPo8cRcR9Q;

	public IReadOnlyList<DraftPoint> Polygon
	{
		[CompilerGenerated]
		get
		{
			return QYiltzkGxNQ;
		}
	}

	public IReadOnlyList<DraftPoint> RawPolygon
	{
		[CompilerGenerated]
		get
		{
			return RNelzV8hIF7;
		}
	}

	public DraftSegment CenterLine
	{
		[CompilerGenerated]
		get
		{
			return AwklzneQJ6p;
		}
	}

	public double ThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return MUClzs1TnHx;
		}
	}

	public double RawThicknessMm
	{
		[CompilerGenerated]
		get
		{
			return LurlzHsGVnO;
		}
	}

	public DraftSegment RawCenterLine
	{
		[CompilerGenerated]
		get
		{
			return VpmlzU7If2G;
		}
	}

	public DraftSegment? RawExteriorFace
	{
		[CompilerGenerated]
		get
		{
			return Y1YlzLBBWoZ;
		}
	}

	public DraftSegment? RawInteriorFace
	{
		[CompilerGenerated]
		get
		{
			return hk5lzCJHBe7;
		}
	}

	public bool HasRawFaces
	{
		get
		{
			if (!RawExteriorFace.HasValue)
			{
				return false;
			}
			return RawInteriorFace.HasValue;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return YxSlziT2TFN;
		}
	}

	public string WallTypeName
	{
		[CompilerGenerated]
		get
		{
			return m2elze6NWxu;
		}
	}

	public UnderlayWall(IReadOnlyList<DraftPoint> ireadOnlyList_2, DraftSegment draftSegment_2, double double_2, string string_2, string string_3, double? nullable_2 = null, DraftSegment? nullable_3 = null, DraftSegment? nullable_4 = null, DraftSegment? nullable_5 = null)
	{
		QYiltzkGxNQ = ireadOnlyList_2;
		AwklzneQJ6p = draftSegment_2;
		MUClzs1TnHx = double_2;
		YxSlziT2TFN = string_2;
		m2elze6NWxu = string_3;
		LurlzHsGVnO = ((nullable_2.HasValue && !(nullable_2.Value <= 0.0)) ? nullable_2.Value : double_2);
		VpmlzU7If2G = nullable_3 ?? draftSegment_2;
		Y1YlzLBBWoZ = nullable_4;
		hk5lzCJHBe7 = nullable_5;
		if (!nullable_4.HasValue || !nullable_5.HasValue)
		{
			RNelzV8hIF7 = ireadOnlyList_2;
			return;
		}
		RNelzV8hIF7 = new List<DraftPoint>
		{
			nullable_4.Value.Start,
			nullable_4.Value.End,
			nullable_5.Value.End,
			nullable_5.Value.Start
		};
	}

	internal static bool fcahPSQI4RQOevIo1FSQ()
	{
		return JZ3bejQIEorPo8cRcR9Q == null;
	}
}
