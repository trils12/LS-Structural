using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayDoor
{
	[CompilerGenerated]
	private readonly DraftPoint oyflz9opnMG;

	[CompilerGenerated]
	private readonly DraftVector2 IXolzxfqYaR;

	[CompilerGenerated]
	private readonly double byAlzmeQfQK;

	[CompilerGenerated]
	private readonly DraftPoint VBxlzjDDoKW;

	[CompilerGenerated]
	private readonly double C7blzNaAIFi;

	[CompilerGenerated]
	private readonly string dpglzcgY2fN;

	[CompilerGenerated]
	private readonly string IQ6lzTHtjeH;

	private static object MZ6pPEQIkkchsKo9IM6J;

	public DraftPoint Location
	{
		[CompilerGenerated]
		get
		{
			return oyflz9opnMG;
		}
	}

	public DraftVector2 Direction
	{
		[CompilerGenerated]
		get
		{
			return IXolzxfqYaR;
		}
	}

	public double WidthMm
	{
		[CompilerGenerated]
		get
		{
			return byAlzmeQfQK;
		}
	}

	public DraftPoint HingePoint
	{
		[CompilerGenerated]
		get
		{
			return VBxlzjDDoKW;
		}
	}

	public double SwingAngleDegrees
	{
		[CompilerGenerated]
		get
		{
			return C7blzNaAIFi;
		}
	}

	public string LevelName
	{
		[CompilerGenerated]
		get
		{
			return dpglzcgY2fN;
		}
	}

	public string DoorTypeName
	{
		[CompilerGenerated]
		get
		{
			return IQ6lzTHtjeH;
		}
	}

	public UnderlayDoor(DraftPoint draftPoint_2, DraftVector2 draftVector2_1, double double_1, DraftPoint draftPoint_3, double double_2, string string_2, string string_3)
	{
		oyflz9opnMG = draftPoint_2;
		IXolzxfqYaR = draftVector2_1;
		byAlzmeQfQK = double_1;
		VBxlzjDDoKW = draftPoint_3;
		C7blzNaAIFi = double_2;
		dpglzcgY2fN = string_2;
		IQ6lzTHtjeH = string_3;
	}

	internal static bool li4taYQIAJW5QGcp4re6()
	{
		return MZ6pPEQIkkchsKo9IM6J == null;
	}
}
