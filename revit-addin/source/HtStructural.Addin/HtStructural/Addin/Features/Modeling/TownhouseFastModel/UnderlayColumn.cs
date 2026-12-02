using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayColumn
{
	[CompilerGenerated]
	private readonly DraftPoint FculzhDabiA;

	[CompilerGenerated]
	private readonly IReadOnlyList<DraftPoint> VhKlzw1qcaU;

	[CompilerGenerated]
	private readonly double UkulzQNdpcK;

	[CompilerGenerated]
	private readonly double kuKlz6Yn9dP;

	[CompilerGenerated]
	private readonly string JKPlzrqnHRi;

	[CompilerGenerated]
	private readonly string EcalzXxkWK3;

	[CompilerGenerated]
	private readonly double GO0lz0RI1C8;

	public DraftPoint Location
	{
		[CompilerGenerated]
		get
		{
			return FculzhDabiA;
		}
	}

	public IReadOnlyList<DraftPoint> Polygon
	{
		[CompilerGenerated]
		get
		{
			return VhKlzw1qcaU;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return UkulzQNdpcK;
		}
	}

	public double DepthMm
	{
		[CompilerGenerated]
		get
		{
			return kuKlz6Yn9dP;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return JKPlzrqnHRi;
		}
	}

	public string ColumnTypeName
	{
		[CompilerGenerated]
		get
		{
			return EcalzXxkWK3;
		}
	}

	public double RotationDegrees
	{
		[CompilerGenerated]
		get
		{
			return GO0lz0RI1C8;
		}
	}

	public UnderlayColumn(DraftPoint draftPoint_0, IReadOnlyList<DraftPoint> ireadOnlyList_1, double double_3, double double_4, string string_2, string string_3, double double_5 = 0.0)
	{
		FculzhDabiA = draftPoint_0;
		VhKlzw1qcaU = ireadOnlyList_1;
		UkulzQNdpcK = double_3;
		kuKlz6Yn9dP = double_4;
		JKPlzrqnHRi = string_2;
		EcalzXxkWK3 = string_3;
		GO0lz0RI1C8 = double_5;
	}
}
